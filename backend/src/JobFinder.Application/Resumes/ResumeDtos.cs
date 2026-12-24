using System.Text.Json;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Resumes;

public enum ResumeFileType { Pdf, Docx }

public record ResumeSummaryDto(
    int Id, string FileName, long FileSizeBytes, ResumeStatus Status, DateTime UploadedAtUtc, int? OverallScore);

public record ResumeListDto(IReadOnlyList<ResumeSummaryDto> Resumes, bool IsAiConfigured);

public record ResumeDetailDto(
    int Id, string FileName, long FileSizeBytes, ResumeStatus Status, DateTime UploadedAtUtc,
    string ExtractedText, bool IsAiConfigured, ResumeAnalysisDto? Analysis);

public record ResumeAnalysisDto(
    DateTime AnalyzedAtUtc, string AiModel, int OverallScore, int AtsScore, decimal? TotalExperienceYears,
    string? Summary, string? TechnicalSkillAnalysis, string? ExperienceAnalysis,
    IReadOnlyList<string> Strengths, IReadOnlyList<string> Weaknesses, IReadOnlyList<string> RecommendedSkills,
    IReadOnlyList<string> AtsSuggestions, IReadOnlyList<string> RecommendedRoles,
    IReadOnlyList<string> RecommendedCompanies, ResumeFacts? Facts)
{
    public static ResumeAnalysisDto From(ResumeAnalysis a) => new(
        a.CreatedAtUtc, a.AiModel, a.OverallScore, a.AtsScore, a.TotalExperienceYears,
        a.Summary, a.TechnicalSkillAnalysis, a.ExperienceAnalysis,
        a.Strengths, a.Weaknesses, a.RecommendedSkills, a.AtsSuggestions, a.RecommendedRoles, a.RecommendedCompanies,
        a.ExtractedDataJson is null ? null : JsonSerializer.Deserialize<ResumeFacts>(a.ExtractedDataJson));
}

public record ResumeFileDto(Stream Content, string ContentType, string FileName);
