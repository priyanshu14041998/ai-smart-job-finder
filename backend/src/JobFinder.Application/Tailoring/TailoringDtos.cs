using System.ComponentModel.DataAnnotations;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Tailoring;

public record ResumeContent(
    string FullName, string? Headline, List<string> Contact, string? Summary, List<string> Skills,
    List<ResumeEntry> Experience, List<ResumeEntry> Projects, List<ResumeEntry> Education, List<string> Certifications);

/// <summary>A job, project or qualification, e.g. "Software Engineer" at "Contoso", "2022 - 2024".</summary>
public record ResumeEntry(string Title, string? Subtitle, string? Period, List<string> Bullets);

/// <summary>What the AI returns.</summary>
public record TailoredDraft(ResumeContent Content, List<string> Changes, List<string> Questions);

public record AnsweredQuestion(string Question, string Answer);

/// <summary>Stored as JSON in CustomizedResume.ContentJson.</summary>
public record TailoredDocument(
    ResumeContent Content, List<string> Changes, List<string> Removed, List<string> Questions, List<AnsweredQuestion> Answers);

/// <summary>Either a listed job, or a pasted title, company and description.</summary>
public record CreateTailoredResumeRequest(
    int? JobId,
    [StringLength(200)] string? JobTitle,
    [StringLength(200)] string? CompanyName,
    [StringLength(20_000)] string? JobDescription);

public record AnswerQuestionsRequest([Required, MaxLength(10)] List<AnsweredQuestion> Answers);

public record TailoredResumeSummaryDto(
    int Id, int? JobId, string JobTitle, string CompanyName, CustomizedResumeStatus Status, DateTime CreatedAtUtc);

public record TailoredResumeDto(
    int Id, int? JobId, string JobTitle, string CompanyName, CustomizedResumeStatus Status, DateTime CreatedAtUtc,
    IReadOnlyList<string> MatchingSkills, IReadOnlyList<string> MissingSkills, string OriginalText, TailoredDocument Document);
