using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

public class JobSource : BaseEntity
{
    public required string Name { get; set; }
    public JobSourceType Type { get; set; }
    public string? BaseUrl { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime? LastSyncedAtUtc { get; set; }
}

public class Job : BaseEntity
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public int JobSourceId { get; set; }
    public JobSource JobSource { get; set; } = null!;

    /// <summary>The source's own identifier; unique per source, so re-importing updates instead of duplicating.</summary>
    public string? ExternalId { get; set; }

    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? Location { get; set; }
    public WorkMode? WorkMode { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public decimal? MinExperienceYears { get; set; }
    public decimal? MaxExperienceYears { get; set; }
    public string? EducationRequirement { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string? SalaryCurrency { get; set; }
    public required string ApplyUrl { get; set; }
    public DateTime? PostedAtUtc { get; set; }

    /// <summary>When the listing was last confirmed at its source; shown to users as "last updated".</summary>
    public DateTime LastVerifiedAtUtc { get; set; }

    /// <summary>False when the listing is gone from its source. Maintained by the refresh.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Set by an admin; a refresh does not undo it.</summary>
    public bool IsHidden { get; set; }

    public ICollection<JobSkill> JobSkills { get; } = [];
}

public class JobSkill
{
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public bool IsRequired { get; set; } = true;
}

/// <summary>Explainable match of one resume against one job. The user is reached through the resume.</summary>
public class JobMatch : BaseEntity
{
    public int ResumeId { get; set; }
    public Resume Resume { get; set; } = null!;
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public int SkillsScore { get; set; }
    public int ExperienceScore { get; set; }
    public int EducationScore { get; set; }
    public int LocationScore { get; set; }
    public int OverallScore { get; set; }
    public string? Explanation { get; set; }
    public List<string> MatchedSkills { get; set; } = [];
    public List<string> MissingSkills { get; set; } = [];
}

/// <summary>One job search by a user, for "recent searches" and the admin's activity report.</summary>
public class JobSearch
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string Query { get; set; }
    public DateTime SearchedAtUtc { get; set; }
}

public class SavedJob
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public DateTime SavedAtUtc { get; set; }
}

public class AppliedJob : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public int? CustomizedResumeId { get; set; }
    public CustomizedResume? CustomizedResume { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAtUtc { get; set; }
    public string? Notes { get; set; }
}
