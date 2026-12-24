using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

public class Company : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? CareersUrl { get; set; }
    public string? Headquarters { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>The public job feed behind the company's career page, if it has one that we can read.</summary>
    public int? JobSourceId { get; set; }
    public JobSource? JobSource { get; set; }

    /// <summary>The company's identifier at that feed, e.g. "Nagarro1".</summary>
    public string? JobBoardToken { get; set; }

    /// <summary>A company can be, for example, both "MNC" (size) and "Product-Based" (business model).</summary>
    public ICollection<CompanyCategory> Categories { get; } = [];
    public ICollection<Job> Jobs { get; } = [];
}

public class CompanyCategory : BaseEntity
{
    public required string Name { get; set; }
    public CompanyCategoryType Type { get; set; }
    public string? Description { get; set; }
    public ICollection<Company> Companies { get; } = [];
}
