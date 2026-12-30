using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Jobs;

public interface IJobService
{
    Task<JobPageDto> SearchAsync(int userId, JobQuery query, CancellationToken ct = default);
    Task<JobDetailDto> GetAsync(int userId, int jobId, CancellationToken ct = default);
    Task<JobFiltersDto> GetFiltersAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<SearchLinkDto>> GetSearchLinksAsync(int userId, string? search, string? location, CancellationToken ct = default);
    Task<CompanyRecommendationsDto> RecommendCompaniesAsync(int userId, string? location = null, CancellationToken ct = default);
    Task<UserDashboardDto> GetDashboardAsync(int userId, CancellationToken ct = default);
    Task SetSavedAsync(int userId, int jobId, bool isSaved, CancellationToken ct = default);
    Task SetApplicationAsync(int userId, int jobId, SetApplicationRequest request, CancellationToken ct = default);
    Task RemoveApplicationAsync(int userId, int jobId, CancellationToken ct = default);
}

public class JobService(
    IJobRepository jobs, IResumeRepository resumes, IUserRepository users, IUnitOfWork unitOfWork, TimeProvider clock) : IJobService
{
    private const int GoodMatch = 60;
    private const string Uncategorized = "More companies";

    private DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    public async Task<JobPageDto> SearchAsync(int userId, JobQuery query, CancellationToken ct = default)
    {
        query = query with { Search = query.Search?.Trim() };
        if (!string.IsNullOrEmpty(query.Search) && query.Page == 1)
            await jobs.LogSearchAsync(userId, query.Search, UtcNow, ct);

        var candidate = await GetCandidateAsync(userId, ct);
        var ranked = Rank(await jobs.GetRankingRowsAsync(userId, query, ct), candidate, query.Sort);
        var page = await LoadAsync(userId, ranked.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize), ct);

        return new JobPageDto(
            new PagedResult<JobDto>(page, query.Page, query.PageSize, ranked.Count),
            candidate is not null, await jobs.GetLastUpdatedAsync(ct));
    }

    public async Task<JobDetailDto> GetAsync(int userId, int jobId, CancellationToken ct = default)
    {
        var job = (await jobs.GetJobsAsync(userId, [jobId], ct)).SingleOrDefault() ?? throw new NotFoundException("Job not found.");
        var candidate = await GetCandidateAsync(userId, ct);
        var requirements = new JobRequirements(
            job.Skills, job.MinExperienceYears, job.EducationRequirement is not null, job.Location, job.WorkMode);
        return new JobDetailDto(
            job with { Match = candidate is null ? null : JobMatcher.Match(candidate, requirements) },
            await jobs.GetDescriptionAsync(jobId, ct) ?? "");
    }

    public Task<JobFiltersDto> GetFiltersAsync(int userId, CancellationToken ct = default) => jobs.GetFiltersAsync(userId, ct);

    public async Task<IReadOnlyList<SearchLinkDto>> GetSearchLinksAsync(
        int userId, string? search, string? location, CancellationToken ct = default)
    {
        var user = await users.GetWithPreferencesAsync(userId, ct);
        var what = FirstText(search, user?.Preference?.PreferredRoles.FirstOrDefault(), "software developer");
        var where = FirstText(location, user?.Preference?.PreferredLocations.FirstOrDefault(), "India");
        string q = Uri.EscapeDataString(what), l = Uri.EscapeDataString(where);
        var inIndia = where.Equals("India", StringComparison.OrdinalIgnoreCase);
        static string Slug(string s) => string.Join('-',
            s.ToLowerInvariant().Replace("#", " sharp").Replace("+", " plus")
                .Split([.. " .,/&-"], StringSplitOptions.RemoveEmptyEntries).Select(Uri.EscapeDataString));

        return
        [
            new("Naukri", $"https://www.naukri.com/{Slug(what)}-jobs-in-{Slug(where)}", "India's largest job site"),
            new("Indeed", $"https://in.indeed.com/jobs?q={q}&l={l}", "All kinds of companies"),
            new("LinkedIn", $"https://www.linkedin.com/jobs/search/?keywords={q}&location={l}", "Jobs and recruiters"),
            new("Foundit", $"https://www.foundit.in/srp/results?query={q}&locations={l}", "Formerly Monster India"),
            new("Hirist", $"https://www.hirist.com/k/{Slug(what)}-jobs-in-{Slug(where)}", "Only tech jobs"),
            new("Internshala", inIndia
                ? $"https://internshala.com/jobs/keywords-{q}/"
                : $"https://internshala.com/jobs/{Slug(what)}-jobs-in-{Slug(where)}/", "Freshers and internships"),
            new("Google Jobs", $"https://www.google.com/search?q={q}+jobs+in+{l}&udm=8", "Many job sites at once"),
            // These have fixed pages instead of a free search, so the job title is not passed on.
            new("Wellfound", $"https://wellfound.com/role/l/software-engineer/{(where == "Bengaluru" ? "bangalore" : Slug(where))}", "Software jobs at startups", true),
            new("Y Combinator", "https://www.ycombinator.com/jobs/role/software-engineer/india", "Startups funded by Y Combinator", true),
            new("Top Startups", $"https://topstartups.io/jobs/?job_location={l}", "Funded startups, all roles", true),
        ];
    }

    public async Task<CompanyRecommendationsDto> RecommendCompaniesAsync(int userId, string? location = null, CancellationToken ct = default)
    {
        var lastUpdated = await jobs.GetLastUpdatedAsync(ct);
        var candidate = await GetCandidateAsync(userId, ct);
        if (candidate is null) return new CompanyRecommendationsDto(false, lastUpdated, []);

        var companies = (await jobs.GetCompaniesAsync(ct)).ToDictionary(c => c.Id);
        // Based on open jobs only: a company is as good as its three best openings for this person.
        var scored = Rank(await jobs.GetRankingRowsAsync(userId, new JobQuery(Location: location), ct), candidate, JobSort.BestMatch)
            .Where(r => companies.ContainsKey(r.Row.CompanyId))
            .GroupBy(r => r.Row.CompanyId)
            .Select(g => (Company: companies[g.Key], Open: g.Count(), Best: g.First(), Score: g.Take(3).Average(r => r.Match?.Overall ?? 0)))
            .Where(c => c.Score > 0)
            .OrderByDescending(c => c.Score).ThenByDescending(c => c.Open)
            .ToList();
        var titles = await jobs.GetTitlesAsync([.. scored.Select(c => c.Best.Row.Id)], ct);

        var categories = await jobs.GetCategoriesAsync(ct);
        var groups = categories.Select(c => c.Name).Append(Uncategorized).Select(category => new CompanyGroupDto(category,
            [.. scored.Where(c => c.Company.Categories.Contains(category) || (category == Uncategorized && c.Company.Categories.Count == 0))
                .Select(c => new CompanyRecommendationDto(
                    c.Company.Id, c.Company.Name, c.Company.Categories, c.Company.CareersUrl, c.Open,
                    c.Best.Match!.Overall, c.Best.Row.Id, titles[c.Best.Row.Id]))])).Where(g => g.Category != Uncategorized || g.Companies.Count > 0);
        return new CompanyRecommendationsDto(true, lastUpdated, [.. groups]);
    }

    public async Task<UserDashboardDto> GetDashboardAsync(int userId, CancellationToken ct = default)
    {
        var candidate = await GetCandidateAsync(userId, ct);
        var ranked = Rank(await jobs.GetRankingRowsAsync(userId, new JobQuery(), ct), candidate, JobSort.BestMatch);
        var resume = await resumes.GetLatestAsync(userId, ct);
        var analysis = resume?.Analyses.MaxBy(a => a.Id);
        var applications = await jobs.CountApplicationsAsync(userId, ct);

        return new UserDashboardDto(
            ranked.Count, ranked.Count(r => r.Match?.Overall >= GoodMatch), analysis?.OverallScore,
            await resumes.CountAsync(userId, ct), await jobs.CountSavedAsync(userId, ct), applications.Sum(a => a.Count),
            candidate is null ? [] : await LoadAsync(userId, ranked.Where(r => r.Match is not null).Take(5), ct),
            await jobs.GetRecentSearchesAsync(userId, ct),
            analysis is null ? [] : [.. analysis.Weaknesses.Concat(analysis.AtsSuggestions).Take(5)],
            applications, await jobs.GetLastUpdatedAsync(ct));
    }

    public async Task SetSavedAsync(int userId, int jobId, bool isSaved, CancellationToken ct = default)
    {
        await EnsureJobExistsAsync(jobId, ct);
        var saved = await jobs.FindSavedAsync(userId, jobId, ct);
        if (isSaved && saved is null) jobs.Add(new SavedJob { UserId = userId, JobId = jobId, SavedAtUtc = UtcNow });
        else if (!isSaved && saved is not null) jobs.Remove(saved);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetApplicationAsync(int userId, int jobId, SetApplicationRequest request, CancellationToken ct = default)
    {
        await EnsureJobExistsAsync(jobId, ct);
        var applied = await jobs.FindAppliedAsync(userId, jobId, ct);
        if (applied is null)
        {
            applied = new AppliedJob { UserId = userId, JobId = jobId, AppliedAtUtc = UtcNow };
            jobs.Add(applied);
        }
        applied.Status = request.Status!.Value;
        applied.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveApplicationAsync(int userId, int jobId, CancellationToken ct = default)
    {
        if (await jobs.FindAppliedAsync(userId, jobId, ct) is not { } applied) return;
        jobs.Remove(applied);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private record Ranked(JobRankingRow Row, JobMatchDto? Match);

    private static List<Ranked> Rank(List<JobRankingRow> rows, Candidate? candidate, JobSort sort)
    {
        var ranked = rows.Select(r => new Ranked(r, candidate is null ? null : JobMatcher.Match(candidate, r.Requirements)));
        // Stable sort: equally good matches stay newest first.
        return [.. sort == JobSort.BestMatch && candidate is not null
            ? ranked.OrderByDescending(r => r.Match?.Overall ?? -1)
            : ranked];
    }

    private async Task<List<JobDto>> LoadAsync(int userId, IEnumerable<Ranked> page, CancellationToken ct)
    {
        var wanted = page.ToList();
        var byId = (await jobs.GetJobsAsync(userId, [.. wanted.Select(r => r.Row.Id)], ct)).ToDictionary(j => j.Id);
        return [.. wanted.Where(r => byId.ContainsKey(r.Row.Id)).Select(r => byId[r.Row.Id] with { Match = r.Match })];
    }

    /// <summary>Built from the newest resume and the user's preferences; null when there is no resume.</summary>
    private async Task<Candidate?> GetCandidateAsync(int userId, CancellationToken ct)
    {
        if (await resumes.GetLatestAsync(userId, ct) is not { ExtractedText: { } text } resume) return null;
        var user = await users.GetWithPreferencesAsync(userId, ct);
        return new Candidate(
            SkillCatalog.WithImplied(SkillCatalog.Find(text)),
            user?.Profile?.TotalExperienceYears ?? resume.Analyses.MaxBy(a => a.Id)?.TotalExperienceYears,
            JobTextParser.MentionsDegree(text),
            user?.Preference?.PreferredLocations ?? []);
    }

    private async Task EnsureJobExistsAsync(int jobId, CancellationToken ct)
    {
        if (await jobs.GetByIdAsync(jobId, ct) is null) throw new NotFoundException("Job not found.");
    }

    private static string FirstText(params string?[] values) => values.First(v => !string.IsNullOrWhiteSpace(v))!.Trim();
}
