using System.Text.Json;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Resumes;

public interface IResumeService
{
    Task<ResumeListDto> ListAsync(int userId, CancellationToken ct = default);
    Task<ResumeDetailDto> GetAsync(int userId, int resumeId, CancellationToken ct = default);
    Task<ResumeDetailDto> UploadAsync(int userId, string fileName, byte[] content, CancellationToken ct = default);
    Task<ResumeDetailDto> AnalyzeAsync(int userId, int resumeId, CancellationToken ct = default);
    Task<ResumeFileDto> OpenFileAsync(int userId, int resumeId, CancellationToken ct = default);
    Task DeleteAsync(int userId, int resumeId, CancellationToken ct = default);
}

/// <summary>Every method takes the user's id, and someone else's resume is reported as "not found".</summary>
public class ResumeService(
    IResumeRepository resumes,
    IFileStorage storage,
    IResumeTextExtractor extractor,
    IResumeAnalyzer analyzer,
    IUnitOfWork unitOfWork) : IResumeService
{
    public const int MaxFileSizeBytes = 5 * 1024 * 1024;
    private const int MaxResumesPerUser = 20;
    private const int MinTextLength = 100;
    private const int MaxTextLength = 60_000;

    public async Task<ResumeListDto> ListAsync(int userId, CancellationToken ct = default) =>
        new(await resumes.ListAsync(userId, ct), analyzer.IsConfigured);

    public async Task<ResumeDetailDto> GetAsync(int userId, int resumeId, CancellationToken ct = default) =>
        ToDetail(await FindAsync(userId, resumeId, ct));

    public async Task<ResumeDetailDto> UploadAsync(int userId, string fileName, byte[] content, CancellationToken ct = default)
    {
        var type = DetectType(fileName, content);
        if (await resumes.CountAsync(userId, ct) >= MaxResumesPerUser)
            throw new BusinessRuleException($"You can keep up to {MaxResumesPerUser} resumes. Delete one to upload another.");

        var text = extractor.Extract(content, type).Trim();
        if (text.Length < MinTextLength)
            throw new BusinessRuleException(
                "Almost no text was found in this file. If it is a scan or a photo, export your CV from Word or another editor instead.");
        if (text.Length > MaxTextLength)
            throw new BusinessRuleException("This document is too long to be a resume.");

        var resume = new Resume
        {
            UserId = userId,
            OriginalFileName = CleanFileName(fileName),
            StoredFileName = $"{Guid.NewGuid():N}{(type == ResumeFileType.Pdf ? ".pdf" : ".docx")}",
            ContentType = type == ResumeFileType.Pdf
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            FileSizeBytes = content.Length,
            ExtractedText = text,
            Status = ResumeStatus.TextExtracted,
        };

        await storage.SaveAsync(resume.StoredFileName, content, ct);
        resumes.Add(resume);
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            storage.Delete(resume.StoredFileName);
            throw;
        }
        return ToDetail(resume);
    }

    public async Task<ResumeDetailDto> AnalyzeAsync(int userId, int resumeId, CancellationToken ct = default)
    {
        var resume = await FindAsync(userId, resumeId, ct);
        var text = resume.ExtractedText!;
        var result = await analyzer.AnalyzeAsync(text, ct);

        resume.Analyses.Add(new ResumeAnalysis
        {
            OverallScore = Math.Clamp(result.OverallScore, 0, 100),
            AtsScore = Math.Clamp(result.AtsScore, 0, 100),
            TotalExperienceYears = result.TotalExperienceYears is { } years ? Math.Clamp(years, 0, 70) : null,
            Summary = result.Summary,
            TechnicalSkillAnalysis = result.TechnicalSkillAnalysis,
            ExperienceAnalysis = result.ExperienceAnalysis,
            ExtractedDataJson = JsonSerializer.Serialize(FactChecker.KeepOnlyStated(result.Facts, text)),
            Strengths = result.Strengths,
            Weaknesses = result.Weaknesses,
            RecommendedSkills = result.RecommendedSkills,
            AtsSuggestions = result.AtsSuggestions,
            RecommendedRoles = result.RecommendedRoles,
            RecommendedCompanies = result.RecommendedCompanies,
            AiModel = result.Model,
            InputTokens = result.InputTokens,
            OutputTokens = result.OutputTokens,
        });
        resume.Status = ResumeStatus.Analyzed;
        await unitOfWork.SaveChangesAsync(ct);
        return ToDetail(resume);
    }

    public async Task<ResumeFileDto> OpenFileAsync(int userId, int resumeId, CancellationToken ct = default)
    {
        var resume = await FindAsync(userId, resumeId, ct);
        return new ResumeFileDto(storage.OpenRead(resume.StoredFileName), resume.ContentType, resume.OriginalFileName);
    }

    public async Task DeleteAsync(int userId, int resumeId, CancellationToken ct = default)
    {
        var resume = await FindAsync(userId, resumeId, ct);
        resumes.Remove(resume);
        await unitOfWork.SaveChangesAsync(ct);
        storage.Delete(resume.StoredFileName);
    }

    private async Task<Resume> FindAsync(int userId, int resumeId, CancellationToken ct) =>
        await resumes.GetWithLatestAnalysisAsync(userId, resumeId, ct) ?? throw new NotFoundException("Resume not found.");

    private ResumeDetailDto ToDetail(Resume r)
    {
        var latest = r.Analyses.MaxBy(a => a.Id);
        return new ResumeDetailDto(
            r.Id, r.OriginalFileName, r.FileSizeBytes, r.Status, r.CreatedAtUtc, r.ExtractedText ?? "",
            analyzer.IsConfigured, latest is null ? null : ResumeAnalysisDto.From(latest));
    }

    /// <summary>Trusts neither the extension nor the browser's content type alone: the first bytes must agree.</summary>
    private static ResumeFileType DetectType(string fileName, byte[] content)
    {
        if (content.Length == 0) throw new BusinessRuleException("The file is empty.");
        if (content.Length > MaxFileSizeBytes) throw new BusinessRuleException("The file is larger than 5 MB.");

        ReadOnlySpan<byte> bytes = content;
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            // Some generators put a few bytes in front of the PDF header.
            ".pdf" when bytes[..Math.Min(1024, bytes.Length)].IndexOf("%PDF-"u8) >= 0 => ResumeFileType.Pdf,
            ".docx" when bytes.StartsWith("PK\u0003\u0004"u8) => ResumeFileType.Docx,
            ".pdf" or ".docx" => throw new BusinessRuleException("The file's content does not match its extension."),
            ".doc" => throw new BusinessRuleException("The old .doc format is not supported. Save your CV as .docx or PDF."),
            _ => throw new BusinessRuleException("Please upload a PDF or DOCX file."),
        };
    }

    private static string CleanFileName(string fileName)
    {
        var name = new string([.. Path.GetFileName(fileName).Where(c => !char.IsControl(c))]);
        return name.Length <= 255 ? name : name[..200] + Path.GetExtension(name);
    }
}
