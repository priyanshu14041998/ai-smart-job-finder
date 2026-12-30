using System.ComponentModel.DataAnnotations;
using JobFinder.Application.Common;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Jobs;

public enum JobSort { BestMatch, Newest }
public enum JobTracking { All, Saved, Applied }

public record JobQuery(
    [StringLength(100)] string? Search = null,
    int? CompanyId = null,
    int? CategoryId = null,
    [StringLength(100)] string? Location = null,
    [StringLength(100)] string? Skill = null,
    [Range(0, 50)] int? MaxExperience = null,
    JobSort Sort = JobSort.BestMatch,
    JobTracking Tracking = JobTracking.All,
    [Range(1, 10_000)] int Page = 1,
    [Range(1, 50)] int PageSize = 10);

/// <summary>Everything about a job except its long description.</summary>
public record JobDto(
    int Id, string Title, int CompanyId, string CompanyName, IReadOnlyList<string> CompanyCategories,
    string? Location, WorkMode? WorkMode, EmploymentType? EmploymentType,
    decimal? MinExperienceYears, decimal? MaxExperienceYears, string? EducationRequirement,
    decimal? SalaryMin, decimal? SalaryMax, string? SalaryCurrency,
    IReadOnlyList<string> Skills, DateTime? PostedAtUtc, DateTime LastVerifiedAtUtc, bool IsActive,
    string SourceName, string ApplyUrl, bool IsSaved, ApplicationStatus? ApplicationStatus, string? ApplicationNotes)
{
    public JobMatchDto? Match { get; init; }
}

public record JobDetailDto(JobDto Job, string Description);

/// <summary>The part of a job that ranking needs, so that all jobs can be compared without loading descriptions.</summary>
public record JobRankingRow(
    int Id, int CompanyId, DateTime? PostedAtUtc, List<string> Skills, decimal? MinExperienceYears, bool AsksForDegree,
    string? Location, WorkMode? WorkMode)
{
    public JobRequirements Requirements => new(Skills, MinExperienceYears, AsksForDegree, Location, WorkMode);
}

public record JobPageDto(PagedResult<JobDto> Jobs, bool HasResume, DateTime? LastUpdatedAtUtc);

public record OptionDto(int Id, string Name);
/// <param name="ForStartups">A site that lists only startup jobs.</param>
public record SearchLinkDto(string Name, string Url, string Hint, bool ForStartups = false);
public record JobFiltersDto(
    IReadOnlyList<OptionDto> Companies, IReadOnlyList<OptionDto> Categories,
    IReadOnlyList<string> Locations, IReadOnlyList<string> Skills, IReadOnlyList<string> RecentSearches);

public record CompanyRecommendationDto(
    int CompanyId, string Name, IReadOnlyList<string> Categories, string? CareersUrl, int OpenJobs, int BestMatch, int BestJobId, string BestJobTitle);
public record CompanyGroupDto(string Category, IReadOnlyList<CompanyRecommendationDto> Companies);
public record CompanyRecommendationsDto(bool HasResume, DateTime? LastUpdatedAtUtc, IReadOnlyList<CompanyGroupDto> Groups);
public record CompanyInfo(int Id, string Name, List<string> Categories, string? CareersUrl);

public record SetApplicationRequest([Required] ApplicationStatus? Status, [StringLength(2000)] string? Notes);

public record UserDashboardDto(
    int TotalJobs, int GoodMatches, int? ResumeScore, int ResumeCount, int SavedJobs, int AppliedJobs,
    IReadOnlyList<JobDto> BestMatches, IReadOnlyList<string> RecentSearches, IReadOnlyList<string> ResumeSuggestions,
    IReadOnlyList<ApplicationCountDto> Applications, DateTime? LastUpdatedAtUtc);
public record ApplicationCountDto(ApplicationStatus Status, int Count);

public record JobSyncResult(int Companies, int FailedCompanies, int ActiveJobs, DateTime FinishedAtUtc);
