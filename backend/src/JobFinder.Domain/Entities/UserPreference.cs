using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

public class UserPreference : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Short lists that are always read and written as a whole; EF stores them as JSON arrays.
    public List<string> PreferredRoles { get; set; } = [];
    public List<string> PreferredLocations { get; set; } = [];

    public WorkMode? PreferredWorkMode { get; set; }
    public decimal? ExpectedSalaryMin { get; set; }
    public string? SalaryCurrency { get; set; }
}
