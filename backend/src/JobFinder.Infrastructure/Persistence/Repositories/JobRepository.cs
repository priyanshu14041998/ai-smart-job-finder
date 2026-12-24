using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Infrastructure.Persistence.Repositories;

public class JobRepository(AppDbContext db) : Repository<Job>(db), IJobRepository
{
    private const int KeptSearchesPerUser = 50;

    private IQueryable<Job> OpenJobs => Db.Jobs.Where(j => j.IsActive && !j.IsHidden && j.Company.IsActive && j.JobSource.IsEnabled);

    public async Task<List<JobRankingRow>> GetRankingRowsAsync(int userId, JobQuery q, CancellationToken ct = default)
    {
        // Saved and applied jobs stay visible after the listing closes, so nobody loses their history.
        var jobs = q.Tracking switch
        {
            JobTracking.Saved => Db.Jobs.Where(j => Db.SavedJobs.Any(s => s.UserId == userId && s.JobId == j.Id)),
            JobTracking.Applied => Db.Jobs.Where(j => Db.AppliedJobs.Any(a => a.UserId == userId && a.JobId == j.Id)),
            _ => OpenJobs,
        };
        if (!string.IsNullOrEmpty(q.Search))
            jobs = jobs.Where(j => j.Title.Contains(q.Search) || j.Company.Name.Contains(q.Search)
                || j.JobSkills.Any(s => s.Skill.Name == q.Search));
        if (q.CompanyId is { } company) jobs = jobs.Where(j => j.CompanyId == company);
        if (q.CategoryId is { } category) jobs = jobs.Where(j => j.Company.Categories.Any(c => c.Id == category));
        if (!string.IsNullOrEmpty(q.Location)) jobs = jobs.Where(j => j.Location!.Contains(q.Location));
        if (!string.IsNullOrEmpty(q.Skill)) jobs = jobs.Where(j => j.JobSkills.Any(s => s.Skill.Name == q.Skill));
        if (q.MaxExperience is { } max) jobs = jobs.Where(j => j.MinExperienceYears == null || j.MinExperienceYears <= max);

        // Joined and sorted here, not in SQL: sorting every job with its skills there needs a memory grant,
        // for which a busy server lets the query wait for many seconds.
        var rows = await jobs.Select(j => new
        {
            j.Id, j.CompanyId, j.PostedAtUtc, j.MinExperienceYears, AsksForDegree = j.EducationRequirement != null, j.Location, j.WorkMode,
        }).ToListAsync(ct);
        var links = (await Db.JobSkills.Where(s => jobs.Any(j => j.Id == s.JobId)).Select(s => new { s.JobId, s.SkillId }).ToListAsync(ct))
            .ToLookup(s => s.JobId, s => s.SkillId);
        var names = await Db.Skills.ToDictionaryAsync(s => s.Id, s => s.Name, ct);
        return [.. rows
            .OrderByDescending(j => j.PostedAtUtc).ThenByDescending(j => j.Id)
            .Select(j => new JobRankingRow(
                j.Id, j.CompanyId, j.PostedAtUtc, [.. links[j.Id].Where(names.ContainsKey).Select(id => names[id]).Order()],
                j.MinExperienceYears, j.AsksForDegree, j.Location, j.WorkMode))];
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

    public Task<string?> GetDescriptionAsync(int jobId, CancellationToken ct = default) =>
        Db.Jobs.Where(j => j.Id == jobId).Select(j => (string?)j.Description).SingleOrDefaultAsync(ct);

    public async Task<JobFiltersDto> GetFiltersAsync(int userId, CancellationToken ct = default)
    {
        var companies = await Db.Companies.Where(c => OpenJobs.Any(j => j.CompanyId == c.Id))
            .OrderBy(c => c.Name).Select(c => new OptionDto(c.Id, c.Name)).ToListAsync(ct);
        var categories = await Db.CompanyCategories.OrderBy(c => c.Id).Select(c => new OptionDto(c.Id, c.Name)).ToListAsync(ct);
        var locations = await OpenJobs.Where(j => j.Location != null).Select(j => j.Location!).Distinct().ToListAsync(ct);
        var skills = await OpenJobs.SelectMany(j => j.JobSkills).GroupBy(s => s.Skill.Name)
            .OrderByDescending(g => g.Count()).Take(60).Select(g => g.Key).ToListAsync(ct);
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
