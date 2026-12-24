using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Infrastructure.Persistence;

/// <summary>Admin screens are plain queries and edits, so this works on the DbContext directly.</summary>
public class AdminCatalogService(AppDbContext db, IFileStorage storage, TimeProvider clock) : IAdminCatalogService
{
    private const int ManualSourceId = 1;

    public Task<PagedResult<AdminCompanyDto>> GetCompaniesAsync(AdminSearchQuery q, CancellationToken ct = default)
    {
        var companies = db.Companies.AsNoTracking();
        if (Search(q) is { } s) companies = companies.Where(c => c.Name.Contains(s));
        return PageAsync(q, companies.OrderBy(c => c.Name).Select(c => new AdminCompanyDto(
            c.Id, c.Name, c.CareersUrl, c.IsActive, c.JobSourceId, c.JobBoardToken,
            c.Categories.OrderBy(x => x.Id).Select(x => x.Id).ToList(), c.Jobs.Count(j => j.IsActive && !j.IsHidden))), ct);
    }

    public async Task CreateCompanyAsync(SaveCompanyRequest request, CancellationToken ct = default)
    {
        var company = new Company { Name = request.Name };
        db.Companies.Add(company);
        await SaveCompanyAsync(company, request, ct);
    }

    public async Task UpdateCompanyAsync(int id, SaveCompanyRequest request, CancellationToken ct = default) =>
        await SaveCompanyAsync(
            await db.Companies.Include(c => c.Categories).SingleOrDefaultAsync(c => c.Id == id, ct) ?? throw new NotFoundException("Company not found."),
            request, ct);

    private async Task SaveCompanyAsync(Company company, SaveCompanyRequest request, CancellationToken ct)
    {
        var token = string.IsNullOrWhiteSpace(request.JobBoardToken) ? null : request.JobBoardToken;
        if (request.JobSourceId is null != token is null)
            throw new BusinessRuleException("Choose a job feed and enter the company's name there, or leave both empty.");
        if (request.JobSourceId is { } sourceId && !await db.JobSources.AnyAsync(s => s.Id == sourceId && s.Type == JobSourceType.Api, ct))
            throw new BusinessRuleException("This job source cannot be read automatically.");
        var categories = await db.CompanyCategories.Where(c => request.CategoryIds.Contains(c.Id)).ToListAsync(ct);
        if (categories.Count != request.CategoryIds.Distinct().Count()) throw new BusinessRuleException("Unknown category.");

        company.Name = request.Name.Trim();
        company.CareersUrl = WebLink(request.CareersUrl);
        company.IsActive = request.IsActive;
        company.JobSourceId = request.JobSourceId;
        company.JobBoardToken = token;
        company.Categories.Clear();
        foreach (var category in categories) company.Categories.Add(category);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        db.CompanyCategories.OrderBy(c => c.Id).Select(c => new AdminCategoryDto(c.Id, c.Name, c.Type, c.Companies.Count)).ToListAsync(ct);

    public async Task CreateCategoryAsync(SaveCategoryRequest request, CancellationToken ct = default)
    {
        db.CompanyCategories.Add(new CompanyCategory { Name = request.Name.Trim(), Type = request.Type!.Value });
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateCategoryAsync(int id, SaveCategoryRequest request, CancellationToken ct = default)
    {
        var category = await db.CompanyCategories.FindAsync([id], ct) ?? throw new NotFoundException("Category not found.");
        category.Name = request.Name.Trim();
        category.Type = request.Type!.Value;
        await db.SaveChangesAsync(ct);
    }

    public Task<List<AdminJobSourceDto>> GetJobSourcesAsync(CancellationToken ct = default) =>
        db.JobSources.OrderBy(s => s.Name).Select(s => new AdminJobSourceDto(
            s.Id, s.Name, s.Type, s.BaseUrl, s.IsEnabled, s.LastSyncedAtUtc, db.Jobs.Count(j => j.JobSourceId == s.Id && j.IsActive))).ToListAsync(ct);

    public async Task SetJobSourceEnabledAsync(int id, bool isEnabled, CancellationToken ct = default)
    {
        var source = await db.JobSources.FindAsync([id], ct) ?? throw new NotFoundException("Job source not found.");
        source.IsEnabled = isEnabled;
        await db.SaveChangesAsync(ct);
    }

    public Task<PagedResult<AdminJobDto>> GetJobsAsync(AdminSearchQuery q, CancellationToken ct = default)
    {
        var jobs = db.Jobs.AsNoTracking();
        if (Search(q) is { } s) jobs = jobs.Where(j => j.Title.Contains(s) || j.Company.Name.Contains(s));
        return PageAsync(q, jobs.OrderByDescending(j => j.Id).Select(j => new AdminJobDto(
            j.Id, j.Title, j.Company.Name, j.Location, j.JobSource.Name, j.ApplyUrl, j.IsActive, j.IsHidden, j.PostedAtUtc)), ct);
    }

    public async Task CreateJobAsync(CreateJobRequest request, CancellationToken ct = default)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct)) throw new BusinessRuleException("Choose a company.");
        var now = clock.GetUtcNow().UtcDateTime;
        var text = $"{request.Title}\n{request.Description}";
        var (min, max) = JobTextParser.Experience(text);
        var job = new Job
        {
            CompanyId = request.CompanyId!.Value, JobSourceId = ManualSourceId, Title = request.Title.Trim(), Description = request.Description.Trim(),
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : JobTextParser.IndianLocation(request.Location) ?? request.Location.Trim(),
            ApplyUrl = WebLink(request.ApplyUrl)!, MinExperienceYears = min, MaxExperienceYears = max,
            EducationRequirement = JobTextParser.Education(request.Description), PostedAtUtc = now, LastVerifiedAtUtc = now,
        };
        var names = SkillCatalog.Find(text);
        var known = await db.Skills.Where(s => names.Contains(s.Name)).ToDictionaryAsync(s => s.Name, StringComparer.OrdinalIgnoreCase, ct);
        foreach (var name in names)
            job.JobSkills.Add(new JobSkill { Skill = known.GetValueOrDefault(name) ?? new Skill { Name = name, Category = SkillCatalog.CategoryOf(name) } });
        db.Jobs.Add(job);
        await db.SaveChangesAsync(ct);
    }

    public async Task SetJobHiddenAsync(int id, bool isHidden, CancellationToken ct = default)
    {
        var job = await db.Jobs.FindAsync([id], ct) ?? throw new NotFoundException("Job not found.");
        job.IsHidden = isHidden;
        await db.SaveChangesAsync(ct);
    }

    public Task<PagedResult<AdminResumeDto>> GetResumesAsync(AdminSearchQuery q, CancellationToken ct = default)
    {
        var resumes = db.Resumes.AsNoTracking();
        if (Search(q) is { } s) resumes = resumes.Where(r => r.User.FullName.Contains(s) || r.User.Email.Contains(s) || r.OriginalFileName.Contains(s));
        return PageAsync(q, resumes.OrderByDescending(r => r.Id).Select(r => new AdminResumeDto(
            r.Id, r.OriginalFileName, r.User.FullName, r.User.Email, r.Status,
            r.Analyses.OrderByDescending(a => a.Id).Select(a => (int?)a.OverallScore).FirstOrDefault(), r.CreatedAtUtc)), ct);
    }

    public async Task<ResumeFileDto> OpenResumeAsync(int id, CancellationToken ct = default)
    {
        var resume = await db.Resumes.FindAsync([id], ct) ?? throw new NotFoundException("Resume not found.");
        return new ResumeFileDto(storage.OpenRead(resume.StoredFileName), resume.ContentType, resume.OriginalFileName);
    }

    public async Task<AdminReportsDto> GetReportsAsync(CancellationToken ct = default)
    {
        var today = clock.GetUtcNow().UtcDateTime.Date;
        var weekAgo = today.AddDays(-7);
        var firstDay = today.AddDays(-13);

        var ai = await db.ResumeAnalysis.GroupBy(_ => 1).Select(g => new
        {
            Count = g.Count(), Average = g.Average(a => (double)a.OverallScore),
            Input = g.Sum(a => (long)a.InputTokens), Output = g.Sum(a => (long)a.OutputTokens),
        }).SingleOrDefaultAsync(ct);
        var registrations = (await db.Users.Where(u => u.CreatedAtUtc >= firstDay).Select(u => u.CreatedAtUtc).ToListAsync(ct)).ToLookup(d => d.Date);
        var applications = await db.AppliedJobs.GroupBy(a => a.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);

        return new AdminReportsDto(
            ai?.Count ?? 0, ai is null ? null : (int)Math.Round(ai.Average), ai?.Input ?? 0, ai?.Output ?? 0,
            await db.CustomizedResumes.CountAsync(ct),
            await db.CustomizedResumes.CountAsync(c => c.Status == CustomizedResumeStatus.Final, ct),
            await db.AIConversationHistory.CountAsync(m => m.Role == AiMessageRole.Assistant, ct),
            await db.JobSearches.CountAsync(s => s.SearchedAtUtc >= weekAgo, ct),
            await db.JobSearches.GroupBy(s => s.Query).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(10)
                .Select(g => new CountDto(g.Key, g.Count())).ToListAsync(ct),
            await db.Jobs.Where(j => j.IsActive).GroupBy(j => j.JobSource.Name).OrderByDescending(g => g.Count())
                .Select(g => new CountDto(g.Key, g.Count())).ToListAsync(ct),
            [.. applications.OrderBy(a => a.Key).Select(a => new CountDto(a.Key.ToString(), a.Count))],
            [.. Enumerable.Range(0, 14).Select(i => firstDay.AddDays(i)).Select(d => new CountDto(d.ToString("yyyy-MM-dd"), registrations[d].Count()))]);
    }

    private static string? Search(AdminSearchQuery q) => string.IsNullOrWhiteSpace(q.Search) ? null : q.Search.Trim();

    /// <summary>[Url] also accepts ftp; these links are shown to users, so only web addresses are allowed.</summary>
    private static string? WebLink(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) && (uri.Scheme is "https" or "http")
            ? uri.ToString()
            : throw new BusinessRuleException("Links must start with https:// or http://.");
    }

    private static async Task<PagedResult<T>> PageAsync<T>(AdminSearchQuery q, IQueryable<T> items, CancellationToken ct) =>
        new(await items.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync(ct), q.Page, q.PageSize, await items.CountAsync(ct));
}
