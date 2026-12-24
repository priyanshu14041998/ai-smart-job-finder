using System.ComponentModel.DataAnnotations;

namespace JobFinder.Application.Admin;

public record UserListItemDto(
    int Id, string FullName, string Email, bool IsActive,
    IReadOnlyList<string> Roles, DateTime CreatedAtUtc, DateTime? LastLoginAtUtc);

public record UserSearchQuery(
    [StringLength(100)] string? Search = null,
    [Range(1, 100_000)] int Page = 1,
    [Range(1, 100)] int PageSize = 10);

public record SetUserStatusRequest([Required] bool? IsActive);

/// <summary>Column names match the result set of dbo.usp_GetAdminDashboardSummary.</summary>
public class DashboardSummaryDto
{
    public int TotalUsers { get; init; }
    public int ActiveUsers { get; init; }
    public int NewUsersLast7Days { get; init; }
    public int TotalResumes { get; init; }
    public int TotalAnalyses { get; init; }
    public int ActiveJobs { get; init; }
    public int ActiveCompanies { get; init; }
    public int EnabledJobSources { get; init; }
}
