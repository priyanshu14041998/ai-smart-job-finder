using System.ComponentModel.DataAnnotations;
using JobFinder.Application.Common;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Admin;

public record AdminSearchQuery(
    [StringLength(100)] string? Search = null, [Range(1, 100_000)] int Page = 1, [Range(1, 100)] int PageSize = 10);

public record AdminCompanyDto(
    int Id, string Name, string? CareersUrl, bool IsActive, int? JobSourceId, string? JobBoardToken,
    IReadOnlyList<int> CategoryIds, int OpenJobs);

public record SaveCompanyRequest(
    [Required, StringLength(200)] string Name,
    [Url, StringLength(500)] string? CareersUrl,
    bool IsActive,
    int? JobSourceId,
    [StringLength(100), RegularExpression(@"[A-Za-z0-9_\-]+", ErrorMessage = "The feed name may contain only letters, digits, - and _.")] string? JobBoardToken,
    [Required] List<int> CategoryIds);

public record AdminCategoryDto(int Id, string Name, CompanyCategoryType Type, int Companies);
public record SaveCategoryRequest([Required, StringLength(100)] string Name, [Required] CompanyCategoryType? Type);

public record AdminJobSourceDto(int Id, string Name, JobSourceType Type, string? BaseUrl, bool IsEnabled, DateTime? LastSyncedAtUtc, int ActiveJobs);
public record SetEnabledRequest([Required] bool? IsEnabled);

public record AdminJobDto(
    int Id, string Title, string CompanyName, string? Location, string SourceName, string ApplyUrl, bool IsActive, bool IsHidden, DateTime? PostedAtUtc);
public record SetHiddenRequest([Required] bool? IsHidden);
public record CreateJobRequest(
    [Required] int? CompanyId,
    [Required, StringLength(200)] string Title,
    [Required, StringLength(20_000, MinimumLength = 50)] string Description,
    [StringLength(200)] string? Location,
    [Required, Url, StringLength(2000)] string ApplyUrl);

public record AdminResumeDto(
    int Id, string FileName, string UserName, string UserEmail, ResumeStatus Status, int? OverallScore, DateTime UploadedAtUtc);

public record CountDto(string Name, int Count);
public record AdminReportsDto(
    int Analyses, int? AverageScore, long InputTokens, long OutputTokens, int TailoredResumes, int ConfirmedResumes, int AssistantReplies,
    int SearchesLast7Days, IReadOnlyList<CountDto> TopSearches, IReadOnlyList<CountDto> JobsBySource,
    IReadOnlyList<CountDto> ApplicationsByStatus, IReadOnlyList<CountDto> NewUsersByDay);

public interface IAdminCatalogService
{
    Task<PagedResult<AdminCompanyDto>> GetCompaniesAsync(AdminSearchQuery query, CancellationToken ct = default);
    Task CreateCompanyAsync(SaveCompanyRequest request, CancellationToken ct = default);
    Task UpdateCompanyAsync(int id, SaveCompanyRequest request, CancellationToken ct = default);
    Task<List<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task CreateCategoryAsync(SaveCategoryRequest request, CancellationToken ct = default);
    Task UpdateCategoryAsync(int id, SaveCategoryRequest request, CancellationToken ct = default);
    Task<List<AdminJobSourceDto>> GetJobSourcesAsync(CancellationToken ct = default);
    Task SetJobSourceEnabledAsync(int id, bool isEnabled, CancellationToken ct = default);
    Task<PagedResult<AdminJobDto>> GetJobsAsync(AdminSearchQuery query, CancellationToken ct = default);
    Task CreateJobAsync(CreateJobRequest request, CancellationToken ct = default);
    Task SetJobHiddenAsync(int id, bool isHidden, CancellationToken ct = default);
    Task<PagedResult<AdminResumeDto>> GetResumesAsync(AdminSearchQuery query, CancellationToken ct = default);
    Task<ResumeFileDto> OpenResumeAsync(int id, CancellationToken ct = default);
    Task<AdminReportsDto> GetReportsAsync(CancellationToken ct = default);
}
