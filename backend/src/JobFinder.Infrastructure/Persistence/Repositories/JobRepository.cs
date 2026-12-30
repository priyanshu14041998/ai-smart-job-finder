using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Infrastructure.Persistence.Repositories;

public class JobRepository(AppDbContext db) : Repository<Job>(db), IJobRepository
{
    private const int KeptSearchesPerUser = 50;

    // Reads over all jobs are plain scans of one table each, combined here. Joins, sorts and groups over that many rows need
    // a memory grant, for which SQL Server on a small or busy machine can let a query wait for many seconds.
    private IQueryable<Job> ListedJobs => Db.Jobs.Where(j => j.IsActive && !j.IsHidden);

    public async Task<List<JobRankingRow>> GetRankingRowsAsync(int userId, JobQuery q, CancellationToken ct = default)
    {
        // Saved and applied jobs stay visible after the listing closes, so nobody loses their history.
        var jobs = q.Tracking switch
        {
            JobTracking.Saved => Db.Jobs.Where(j => Db.SavedJobs.Any(s => s.UserId == userId && s.JobId == j.Id)),
            JobTracking.Applied => Db.Jobs.Where(j => Db.AppliedJobs.Any(a => a.UserId == userId && a.JobId == j.Id)),
            _ => ListedJobs,
        };
        if (q.CompanyId is { } company) jobs = jobs.Where(j => j.CompanyId == company);
        if (!string.IsNullOrEmpty(q.Location)) jobs = jobs.Where(j => j.Location!.Contains(q.Location));
        if (q.MaxExperience is { } max) jobs = jobs.Where(j => j.MinExperienceYears == null || j.MinExperienceYears <= max);

        var search = q.Search ?? "";
        var rows = await jobs.Select(j => new
        {
            j.Id, j.CompanyId, j.JobSourceId, j.PostedAtUtc, j.MinExperienceYears, AsksForDegree = j.EducationRequirement != null,
            j.Location, j.WorkMode, TitleMatches = j.Title.Contains(search),
        }).ToListAsync(ct);

        if (q.Tracking == JobTracking.All)
        {
            var (closedCompanies, disabledSources) = await GetUnlistedAsync(ct);
            rows.RemoveAll(j => closedCompanies.Contains(j.CompanyId) || disabledSources.Contains(j.JobSourceId));
        }
        if (q.CategoryId is { } category)
        {
            var inCategory = await Db.Companies.Where(c => c.Categories.Any(x => x.Id == category)).Select(c => c.Id).ToHashSetAsync(ct);
            rows.RemoveAll(j => !inCategory.Contains(j.CompanyId));
        }

        var names = await Db.Skills.ToDictionaryAsync(s => s.Id, s => s.Name, ct);
        var links = await GetSkillIdsAsync([.. rows.Select(j => j.Id)], ct);
        bool Names(int jobId, string skill) =>
            links[jobId].Any(id => names.TryGetValue(id, out var name) && name.Equals(skill, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(q.Skill)) rows.RemoveAll(j => !Names(j.Id, q.Skill));
        if (search != "")
        {
            var named = await Db.Companies.Where(c => c.Name.Contains(search)).Select(c => c.Id).ToHashSetAsync(ct);
            rows.RemoveAll(j => !j.TitleMatches && !named.Contains(j.CompanyId) && !Names(j.Id, search));
        }

        return [.. rows
            .OrderByDescending(j => j.PostedAtUtc).ThenByDescending(j => j.Id)
            .Select(j => new JobRankingRow(
                j.Id, j.CompanyId, j.PostedAtUtc, [.. links[j.Id].Where(names.ContainsKey).Select(id => names[id]).Order()],
                j.MinExperienceYears, j.AsksForDegree, j.Location, j.WorkMode))];
    }

    /// <summary>The companies and sources that an admin has switched off.</summary>
    private async Task<(HashSet<int> Companies, HashSet<int> Sources)> GetUnlistedAsync(CancellationToken ct) => (
        await Db.Companies.Where(c => !c.IsActive).Select(c => c.Id).ToHashSetAsync(ct),
        await Db.JobSources.Where(s => !s.IsEnabled).Select(s => s.Id).ToHashSetAsync(ct));

    private async Task<ILookup<int, int>> GetSkillIdsAsync(HashSet<int> jobIds, CancellationToken ct)
    {
        const int MaxLookups = 200; // For more jobs, reading the whole narrow table is faster.
        var query = jobIds.Count <= MaxLookups ? Db.JobSkills.Where(s => jobIds.Contains(s.JobId)) : Db.JobSkills;
        return (await query.Select(s => new { s.JobId, s.SkillId }).ToListAsync(ct))
            .Where(s => jobIds.Contains(s.JobId)).ToLookup(s => s.JobId, s => s.SkillId);
    }

    public Task<List<JobDto>> GetJobsAsync(int userId, IReadOnlyCollection<int> jobIds, CancellationToken ct = default) =>
        Db.Jobs.AsSplitQuery()
            .Where(j => jobIds.Contains(j.Id))
            .OrderBy(j => j.Id)
            .Select(j => new JobDto(
                j.Id, j.Title, j.CompanyId, j.Company.Name, j.Company.Categories.OrderBy(c => c.Id).Select(c => c.Name).ToList(),
                j.Location, j.WorkMode, j.EmploymentType, j.MinExperienceYears, j.MaxExperienceYears, j.EducationRequirement,
                j.SalaryMin, j.SalaryMax, j.SalaryCurrency,
                j.JobSkills.OrderBy(s => s.Skill.Name).Select(s => s.Skill.Name).ToList(),
                j.PostedAtUtc, j.LastVerifiedAtUtc, j.IsActive, j.JobSource.Name, j.ApplyUrl,
                Db.SavedJobs.Any(s => s.UserId == userId && s.JobId == j.Id),
                Db.AppliedJobs.Where(a => a.UserId == userId && a.JobId == j.Id).Select(a => (Domain.Enums.ApplicationStatus?)a.Status).FirstOrDefault(),
                Db.AppliedJobs.Where(a => a.UserId == userId && a.JobId == j.Id).Select(a => a.Notes).FirstOrDefault()))
            .ToListAsync(ct);

    public Task<List<OptionDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        Db.CompanyCategories.OrderBy(c => c.Id).Select(c => new OptionDto(c.Id, c.Name)).ToListAsync(ct);

    public Task<Dictionary<int, string>> GetTitlesAsync(IReadOnlyCollection<int> jobIds, CancellationToken ct = default) =>
        Db.Jobs.Where(j => jobIds.Contains(j.Id)).Select(j => new { j.Id, j.Title }).ToDictionaryAsync(j => j.Id, j => j.Title, ct);

    public Task<string?> GetDescriptionAsync(int jobId, CancellationToken ct = default) =>
        Db.Jobs.Where(j => j.Id == jobId).Select(j => (string?)j.Description).SingleOrDefaultAsync(ct);

    public async Task<JobFiltersDto> GetFiltersAsync(int userId, CancellationToken ct = default)
    {
        var (closedCompanies, disabledSources) = await GetUnlistedAsync(ct);
        var open = (await ListedJobs.Select(j => new { j.Id, j.CompanyId, j.JobSourceId, j.Location }).ToListAsync(ct))
            .Where(j => !closedCompanies.Contains(j.CompanyId) && !disabledSources.Contains(j.JobSourceId)).ToList();
        var hiring = open.Select(j => j.CompanyId).ToHashSet();
        var companies = (await Db.Companies.Select(c => new OptionDto(c.Id, c.Name)).ToListAsync(ct))
            .Where(c => hiring.Contains(c.Id)).OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList();
        var categories = await GetCategoriesAsync(ct);
        var locations = open.Where(j => j.Location != null).Select(j => j.Location!).Distinct();
        var names = await Db.Skills.ToDictionaryAsync(s => s.Id, s => s.Name, ct);
        var skills = (await GetSkillIdsAsync([.. open.Select(j => j.Id)], ct)).SelectMany(ids => ids)
            .CountBy(id => id).OrderByDescending(s => s.Value).Take(60).Where(s => names.ContainsKey(s.Key)).Select(s => names[s.Key]);
        return new JobFiltersDto(
            companies, categories, [.. locations.SelectMany(l => l.Split(", ")).Distinct().Order()], [.. skills.Order()],
            await GetRecentSearchesAsync(userId, ct));
    }

    public Task<List<CompanyInfo>> GetCompaniesAsync(CancellationToken ct = default) =>
        Db.Companies.Where(c => c.IsActive)
            .Select(c => new CompanyInfo(c.Id, c.Name, c.Categories.OrderBy(x => x.Id).Select(x => x.Name).ToList(), c.CareersUrl))
            .ToListAsync(ct);

    public Task<DateTime?> GetLastUpdatedAsync(CancellationToken ct = default) =>
        Db.JobSources.MaxAsync(s => s.LastSyncedAtUtc, ct);

    public async Task LogSearchAsync(int userId, string query, DateTime utcNow, CancellationToken ct = default)
    {
        await Db.JobSearches.Where(s => s.UserId == userId && s.Query == query).ExecuteDeleteAsync(ct);
        Db.JobSearches.Add(new JobSearch { UserId = userId, Query = query, SearchedAtUtc = utcNow });
        await Db.SaveChangesAsync(ct);
        await Db.JobSearches.Where(s => s.UserId == userId)
            .OrderByDescending(s => s.Id).Skip(KeptSearchesPerUser).ExecuteDeleteAsync(ct);
    }

    public Task<List<string>> GetRecentSearchesAsync(int userId, CancellationToken ct = default) =>
        Db.JobSearches.Where(s => s.UserId == userId).OrderByDescending(s => s.Id).Take(5).Select(s => s.Query).ToListAsync(ct);

    public Task<SavedJob?> FindSavedAsync(int userId, int jobId, CancellationToken ct = default) =>
        Db.SavedJobs.SingleOrDefaultAsync(s => s.UserId == userId && s.JobId == jobId, ct);

    public Task<AppliedJob?> FindAppliedAsync(int userId, int jobId, CancellationToken ct = default) =>
        Db.AppliedJobs.SingleOrDefaultAsync(a => a.UserId == userId && a.JobId == jobId, ct);

    public void Add(SavedJob saved) => Db.SavedJobs.Add(saved);
    public void Remove(SavedJob saved) => Db.SavedJobs.Remove(saved);
    public void Add(AppliedJob applied) => Db.AppliedJobs.Add(applied);
    public void Remove(AppliedJob applied) => Db.AppliedJobs.Remove(applied);

    public Task<int> CountSavedAsync(int userId, CancellationToken ct = default) => Db.SavedJobs.CountAsync(s => s.UserId == userId, ct);

    public Task<List<ApplicationCountDto>> CountApplicationsAsync(int userId, CancellationToken ct = default) =>
        Db.AppliedJobs.Where(a => a.UserId == userId).GroupBy(a => a.Status)
            .Select(g => new ApplicationCountDto(g.Key, g.Count())).ToListAsync(ct);
}
