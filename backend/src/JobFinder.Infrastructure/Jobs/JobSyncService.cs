using System.Globalization;
using System.Text;
using System.Text.Json;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;
using JobFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace JobFinder.Infrastructure.Jobs;

public class JobSyncService(
    AppDbContext db, IEnumerable<IJobBoardClient> clients, IEnumerable<IJobAggregatorClient> aggregators, TimeProvider clock, ILogger<JobSyncService> logger) : IJobSyncService
{
    private const int ParallelDownloads = 4;
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task<JobSyncResult> SyncAsync(CancellationToken ct = default)
    {
        if (!await Gate.WaitAsync(0, ct)) throw new ConflictException("A job refresh is already running.");
        try
        {
            return await SyncCoreAsync(ct);
        }
        finally
        {
            Gate.Release();
        }
    }

    private async Task<JobSyncResult> SyncCoreAsync(CancellationToken ct)
    {
        var clientByName = clients.ToDictionary(c => c.SourceName);
        var companies = await db.Companies.AsNoTracking()
            .Where(c => c.IsActive && c.JobBoardToken != null && c.JobSource!.IsEnabled)
            .Select(c => new { c.Id, c.Name, SourceId = c.JobSourceId!.Value, SourceName = c.JobSource!.Name, Token = c.JobBoardToken! })
            .ToListAsync(ct);
        var known = (await db.Jobs.AsNoTracking().Where(j => j.ExternalId != null)
                .Select(j => new { j.CompanyId, j.ExternalId }).ToListAsync(ct))
            .ToLookup(j => j.CompanyId, j => j.ExternalId!);
        var skillIds = await db.Skills.ToDictionaryAsync(s => s.Name, s => s.Id, StringComparer.OrdinalIgnoreCase, ct);

        var failed = 0;
        var syncedSources = new HashSet<int>();
        foreach (var batch in companies.Where(c => clientByName.ContainsKey(c.SourceName)).Chunk(ParallelDownloads))
        {
            var downloads = await Task.WhenAll(batch.Select(async company =>
            {
                try
                {
                    return (company, Jobs: await clientByName[company.SourceName].GetJobsAsync(company.Token, known[company.Id].ToHashSet(), ct));
                }
                catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is OperationCanceledException && !ct.IsCancellationRequested))
                {
                    // Its existing jobs stay as they are; "last verified" shows their age.
                    logger.LogWarning(ex, "Could not refresh the jobs of {Company}", company.Name);
                    return (company, Jobs: (List<ImportedJob>?)null);
                }
            }));

            foreach (var (company, imported) in downloads)
            {
                if (imported is null)
                {
                    failed++;
                    continue;
                }
                await StoreAsync(company.Id, company.SourceId, imported, skillIds, ct);
                syncedSources.Add(company.SourceId);
            }
        }

        foreach (var aggregator in aggregators)
        {
            var source = await db.JobSources.AsNoTracking().SingleOrDefaultAsync(s => s.Name == aggregator.SourceName && s.IsEnabled, ct);
            if (source is null || clock.GetUtcNow().UtcDateTime - source.LastSyncedAtUtc < aggregator.MinInterval) continue;
            try
            {
                await StoreAggregatedAsync(source.Id, await aggregator.GetJobsAsync(ct), skillIds, ct);
                syncedSources.Add(source.Id);
            }
            // Data that cannot be stored is included: trying again soon would only use up the site's daily limit.
            catch (Exception ex) when (ex is HttpRequestException or JsonException or ConflictException || (ex is OperationCanceledException && !ct.IsCancellationRequested))
            {
                db.ChangeTracker.Clear();
                logger.LogWarning(ex, "Could not refresh the jobs of {Source}", aggregator.SourceName);
                failed++;
            }
        }

        var now = clock.GetUtcNow().UtcDateTime;
        await db.JobSources.Where(s => syncedSources.Contains(s.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastSyncedAtUtc, now), ct);
        var active = await db.Jobs.CountAsync(j => j.IsActive, ct);
        logger.LogInformation("Job refresh finished: {Companies} companies, {Failed} failed, {Jobs} active jobs", companies.Count, failed, active);
        return new JobSyncResult(await db.Companies.CountAsync(c => c.Jobs.Any(j => j.IsActive), ct), failed, active, now);
    }

    private async Task StoreAggregatedAsync(int sourceId, List<AggregatedJob> imported, Dictionary<string, int> skillIds, CancellationToken ct)
    {
        var companies = (await db.Companies.AsNoTracking().Select(c => new { c.Id, c.Name, HasOwnFeed = c.JobBoardToken != null }).ToListAsync(ct))
            .GroupBy(c => CleanName(c.Name), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.HasOwnFeed).First(), StringComparer.OrdinalIgnoreCase);
        var byCompany = imported.GroupBy(j => CleanName(j.CompanyName), StringComparer.OrdinalIgnoreCase).Where(g => g.Key != "").ToList();

        var added = byCompany.Where(g => !companies.ContainsKey(g.Key))
            .Select(g => new Company { Name = g.Key, CareersUrl = g.First().CompanyUrl is { } url ? Cut(url, 500) : null }).ToList();
        db.Companies.AddRange(added);
        await db.SaveChangesAsync(ct);
        var ids = added.ToDictionary(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);
        db.ChangeTracker.Clear();

        // The same job can be on two job sites; the first one keeps it.
        var elsewhere = (await db.Jobs.AsNoTracking().Where(j => j.IsActive && j.JobSourceId < sourceId && j.JobSource.Type == JobSourceType.Aggregator)
                .Select(j => new { j.CompanyId, j.Title }).ToListAsync(ct))
            .ToLookup(j => j.CompanyId, j => j.Title);

        var stored = new List<int>();
        foreach (var group in byCompany)
        {
            // A company's own career page is the better source, and using both would show its jobs twice.
            if (companies.TryGetValue(group.Key, out var known) && known.HasOwnFeed) continue;
            var companyId = known?.Id ?? ids[group.Key];
            await StoreAsync(companyId, sourceId, [.. group.Select(j => j.Job).Where(j => !elsewhere[companyId].Contains(j.Title, StringComparer.OrdinalIgnoreCase))], skillIds, ct);
            stored.Add(companyId);
        }
        await db.Jobs.Where(j => j.JobSourceId == sourceId && j.IsActive && !stored.Contains(j.CompanyId))
            .ExecuteUpdateAsync(s => s.SetProperty(j => j.IsActive, false), ct);
    }

    private async Task StoreAsync(
        int companyId, int sourceId, List<ImportedJob> imported, Dictionary<string, int> skillIds, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var existing = await db.Jobs.Include(j => j.JobSkills)
            .Where(j => j.CompanyId == companyId && j.JobSourceId == sourceId && j.ExternalId != null)
            .ToDictionaryAsync(j => j.ExternalId!, ct);

        foreach (var item in imported.DistinctBy(j => j.ExternalId))
        {
            if (!existing.Remove(item.ExternalId, out var job))
            {
                if (string.IsNullOrWhiteSpace(item.Description)) continue;
                job = new Job
                {
                    CompanyId = companyId, JobSourceId = sourceId, ExternalId = item.ExternalId,
                    Title = item.Title, Description = item.Description, ApplyUrl = item.ApplyUrl,
                };
                db.Jobs.Add(job);
            }

            job.Title = Cut(item.Title, 200);
            job.Location = Cut(item.Location, 200);
            job.WorkMode = item.WorkMode;
            job.EmploymentType = item.EmploymentType;
            job.PostedAtUtc = item.PostedAtUtc;
            job.LastVerifiedAtUtc = now;
            job.IsActive = true;
            if (item.Description is not null)
            {
                job.Description = item.Description;
                job.ApplyUrl = item.ApplyUrl;
            }

            // Derived from the text every time, so improvements to the parsers reach existing jobs too.
            var text = $"{job.Title}\n{job.Description}";
            (job.MinExperienceYears, job.MaxExperienceYears) = JobTextParser.Experience(text);
            job.EducationRequirement = JobTextParser.Education(job.Description);
            await SetSkillsAsync(job, SkillCatalog.Find(text), skillIds, ct);
        }

        foreach (var gone in existing.Values) gone.IsActive = false; // No longer on the career page.
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }

    private async Task SetSkillsAsync(Job job, List<string> names, Dictionary<string, int> skillIds, CancellationToken ct)
    {
        var missing = names.Where(n => !skillIds.ContainsKey(n)).Select(n => new Skill { Name = n, Category = SkillCatalog.CategoryOf(n) }).ToList();
        if (missing.Count > 0)
        {
            db.Skills.AddRange(missing);
            await db.SaveChangesAsync(ct);
            foreach (var skill in missing) skillIds[skill.Name] = skill.Id;
        }

        var wanted = names.Select(n => skillIds[n]).ToHashSet();
        foreach (var old in job.JobSkills.Where(s => !wanted.Contains(s.SkillId)).ToList()) job.JobSkills.Remove(old);
        foreach (var id in wanted.Except(job.JobSkills.Select(s => s.SkillId)).ToList()) job.JobSkills.Add(new JobSkill { SkillId = id });
    }

    /// <summary>Without invisible characters and special letter forms, which SQL Server ignores when it compares names.</summary>
    private static string CleanName(string name) => Cut(string.Concat(name.Normalize(NormalizationForm.FormKC)
        .Where(c => char.GetUnicodeCategory(c) is not (UnicodeCategory.Format or UnicodeCategory.Control))).Trim(), 200).Trim();

    private static string Cut(string value, int length) => value.Length <= length ? value : value[..length];
}

/// <summary>Refreshes the jobs at startup if they are old or a source is new, and then at a fixed interval.</summary>
public class JobSyncWorker(IServiceScopeFactory scopes, IConfiguration config, TimeProvider clock, ILogger<JobSyncWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!config.GetValue("JobSync:Enabled", true)) return;
        var interval = TimeSpan.FromHours(Math.Max(1, config.GetValue("JobSync:IntervalHours", 6)));

        while (!stoppingToken.IsCancellationRequested)
        {
            var wait = TimeSpan.FromMinutes(15); // After a failure.
            try
            {
                using var scope = scopes.CreateScope();
                var last = await scope.ServiceProvider.GetRequiredService<IJobRepository>().GetLastUpdatedAsync(stoppingToken);
                // An aggregator without its key is not registered, so it must not count as waiting.
                var aggregators = scope.ServiceProvider.GetServices<IJobAggregatorClient>().Select(a => a.SourceName).ToList();
                var hasNewSource = await scope.ServiceProvider.GetRequiredService<AppDbContext>().JobSources.AnyAsync(
                    s => (s.Type == JobSourceType.Api || aggregators.Contains(s.Name)) && s.IsEnabled && s.LastSyncedAtUtc == null, stoppingToken);
                var due = last is null || hasNewSource ? TimeSpan.Zero : last.Value + interval - clock.GetUtcNow().UtcDateTime;
                if (due <= TimeSpan.Zero)
                {
                    await scope.ServiceProvider.GetRequiredService<IJobSyncService>().SyncAsync(stoppingToken);
                    due = interval;
                }
                wait = due;
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "The scheduled job refresh failed");
            }
            await Task.Delay(wait, clock, stoppingToken);
        }
    }
}
