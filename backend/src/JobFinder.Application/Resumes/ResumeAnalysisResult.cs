using JobFinder.Domain.Enums;

namespace JobFinder.Application.Resumes;

/// <summary>What the AI returns. <see cref="Facts"/> must come from the CV; everything else is assessment or advice.</summary>
public record ResumeAnalysisResult(
    ResumeFacts Facts,
    decimal? TotalExperienceYears,
    int OverallScore,
    int AtsScore,
    string Summary,
    string TechnicalSkillAnalysis,
    string ExperienceAnalysis,
    List<string> Strengths,
    List<string> Weaknesses,
    List<string> RecommendedSkills,
    List<string> AtsSuggestions,
    List<string> RecommendedRoles,
    List<string> RecommendedCompanies)
{
    public string Model { get; init; } = "";
    public int InputTokens { get; init; }
    public int OutputTokens { get; init; }
}

public record ResumeFacts(
    string? FullName,
    string? Email,
    string? Phone,
    string? Location,
    List<SkillFact> Skills,
    List<ExperienceFact> Experience,
    List<EducationFact> Education,
    List<ProjectFact> Projects,
    List<string> Certifications,
    List<string> Achievements);

public record SkillFact(string Name, SkillCategory Category);
public record ExperienceFact(string Company, string? Title, string? Period);
public record EducationFact(string Qualification, string? Institution, string? Year);
public record ProjectFact(string Name, string? Description);
