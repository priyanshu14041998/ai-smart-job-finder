using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

public class Resume : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string OriginalFileName { get; set; }

    /// <summary>Server-generated name; the client-supplied name is never used as a path.</summary>
    public required string StoredFileName { get; set; }

    public required string ContentType { get; set; }
    public long FileSizeBytes { get; set; }
    public string? ExtractedText { get; set; }
    public ResumeStatus Status { get; set; }
    public bool IsPrimary { get; set; }

    public ICollection<ResumeAnalysis> Analyses { get; } = [];
}

/// <summary>One AI run over a resume. A resume may be re-analyzed, so runs are kept as history.</summary>
public class ResumeAnalysis : BaseEntity
{
    public int ResumeId { get; set; }
    public Resume Resume { get; set; } = null!;
    public int OverallScore { get; set; }
    public int AtsScore { get; set; }
    public decimal? TotalExperienceYears { get; set; }
    public string? Summary { get; set; }
    public string? TechnicalSkillAnalysis { get; set; }
    public string? ExperienceAnalysis { get; set; }

    /// <summary>Structured facts found in the CV (contact, education, employers, projects, certifications) as JSON.</summary>
    public string? ExtractedDataJson { get; set; }

    public List<string> Strengths { get; set; } = [];
    public List<string> Weaknesses { get; set; } = [];
    public List<string> RecommendedSkills { get; set; } = [];
    public List<string> AtsSuggestions { get; set; } = [];
    public List<string> RecommendedRoles { get; set; } = [];
    public List<string> RecommendedCompanies { get; set; } = [];

    public required string AiModel { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
}

public class CustomizedResume : BaseEntity
{
    public int ResumeId { get; set; }
    public Resume Resume { get; set; } = null!;

    /// <summary>Null when the user pasted a job description instead of picking a listed job.</summary>
    public int? JobId { get; set; }
    public Job? Job { get; set; }

    public required string TargetJobTitle { get; set; }
    public required string TargetCompanyName { get; set; }

    /// <summary>Snapshot, so the result stays explainable after the listing changes or disappears.</summary>
    public required string JobDescription { get; set; }

    public string? ContentJson { get; set; }
    public List<string> MatchingSkills { get; set; } = [];
    public List<string> MissingSkills { get; set; } = [];
    public CustomizedResumeStatus Status { get; set; }

    /// <summary>When the candidate confirmed that every newly added fact is true.</summary>
    public DateTime? ConfirmedAtUtc { get; set; }
}
