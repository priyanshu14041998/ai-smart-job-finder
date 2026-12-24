using System.Text.Json;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Tailoring;

public interface ITailoringService
{
    Task<List<TailoredResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default);
    Task<TailoredResumeDto> GetAsync(int userId, int id, CancellationToken ct = default);
    Task<TailoredResumeDto> CreateAsync(int userId, CreateTailoredResumeRequest request, CancellationToken ct = default);
    Task<TailoredResumeDto> AnswerAsync(int userId, int id, AnswerQuestionsRequest request, CancellationToken ct = default);
    Task<TailoredResumeDto> ConfirmAsync(int userId, int id, CancellationToken ct = default);
    Task<(byte[] Pdf, string FileName)> GetPdfAsync(int userId, int id, CancellationToken ct = default);
    Task DeleteAsync(int userId, int id, CancellationToken ct = default);
}

public class TailoringService(
    ITailoredResumeRepository tailored, IResumeRepository resumes, IJobRepository jobs,
    IResumeTailor tailor, IResumePdfRenderer pdf, IUnitOfWork unitOfWork, TimeProvider clock) : ITailoringService
{
    private const int MinDescriptionLength = 100;
    private const int MaxAnswerLength = 1000;

    public Task<List<TailoredResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default) => tailored.ListAsync(userId, ct);

    public async Task<TailoredResumeDto> GetAsync(int userId, int id, CancellationToken ct = default) => ToDto(await FindAsync(userId, id, ct));

    public async Task<TailoredResumeDto> CreateAsync(int userId, CreateTailoredResumeRequest request, CancellationToken ct = default)
    {
        var resume = await resumes.GetLatestAsync(userId, ct) ?? throw new BusinessRuleException("Upload your resume first.");
        var (title, company, description) = await GetTargetAsync(userId, request, ct);

        var item = new CustomizedResume
        {
            Resume = resume, JobId = request.JobId, TargetJobTitle = title, TargetCompanyName = company, JobDescription = description,
        };
        await GenerateAsync(item, [], ct);
        tailored.Add(item);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task<TailoredResumeDto> AnswerAsync(int userId, int id, AnswerQuestionsRequest request, CancellationToken ct = default)
    {
        var item = await FindAsync(userId, id, ct);
        var document = ReadDocument(item);

        // Only questions that were really asked count, so this cannot be used to slip other text into the prompt.
        var answers = request.Answers
            .Where(a => document.Questions.Contains(a.Question) && !string.IsNullOrWhiteSpace(a.Answer))
            .Select(a => a with { Answer = a.Answer.Trim() }).ToList();
        if (answers.Count == 0) throw new BusinessRuleException("Answer at least one question.");
        if (answers.Any(a => a.Answer.Length > MaxAnswerLength))
            throw new BusinessRuleException($"Keep each answer below {MaxAnswerLength} characters.");

        await GenerateAsync(item, [.. document.Answers, .. answers], ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task<TailoredResumeDto> ConfirmAsync(int userId, int id, CancellationToken ct = default)
    {
        var item = await FindAsync(userId, id, ct);
        item.Status = CustomizedResumeStatus.Final;
        item.ConfirmedAtUtc = clock.GetUtcNow().UtcDateTime;
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task<(byte[] Pdf, string FileName)> GetPdfAsync(int userId, int id, CancellationToken ct = default)
    {
        var item = await FindAsync(userId, id, ct);
        if (item.Status != CustomizedResumeStatus.Final)
            throw new BusinessRuleException("Confirm that everything in this resume is true before downloading it.");

        var content = ReadDocument(item).Content;
        var name = new string([.. $"{content.FullName} - {item.TargetCompanyName}".Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-')]);
        return (pdf.Render(content), $"{name.Trim()}.pdf");
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken ct = default)
    {
        tailored.Remove(await FindAsync(userId, id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task GenerateAsync(CustomizedResume item, List<AnsweredQuestion> answers, CancellationToken ct)
    {
        var resumeText = item.Resume.ExtractedText!;
        var draft = await tailor.TailorAsync(
            new TailoringInput(resumeText, item.TargetJobTitle, item.TargetCompanyName, item.JobDescription, answers), ct);

        // Answers are the candidate's own statements, so they count as a source; the questions do not.
        var source = string.Join('\n', [resumeText, .. answers.Select(a => a.Answer)]);
        var (content, removed) = TailoredContentChecker.Check(draft.Content, source);
        var asked = answers.Select(a => a.Question).ToHashSet();
        item.ContentJson = JsonSerializer.Serialize(new TailoredDocument(
            content, draft.Changes, removed, [.. draft.Questions.Where(q => !asked.Contains(q)).Distinct().Take(5)], answers));

        var known = SkillCatalog.WithImplied(SkillCatalog.Find(source));
        var required = SkillCatalog.Find($"{item.TargetJobTitle}\n{item.JobDescription}");
        item.MatchingSkills = [.. required.Where(known.Contains)];
        item.MissingSkills = [.. required.Where(s => !known.Contains(s))];
        item.Status = CustomizedResumeStatus.AwaitingConfirmation; // New content always needs a new confirmation.
        item.ConfirmedAtUtc = null;
    }

    private async Task<(string Title, string Company, string Description)> GetTargetAsync(
        int userId, CreateTailoredResumeRequest request, CancellationToken ct)
    {
        if (request.JobId is { } jobId)
        {
            var job = (await jobs.GetJobsAsync(userId, [jobId], ct)).SingleOrDefault() ?? throw new NotFoundException("Job not found.");
            return (job.Title, job.CompanyName, (await jobs.GetDescriptionAsync(jobId, ct))!);
        }
        if (string.IsNullOrWhiteSpace(request.JobTitle) || string.IsNullOrWhiteSpace(request.CompanyName))
            throw new BusinessRuleException("Enter the job title and the company.");
        if (request.JobDescription is not { } text || text.Trim().Length < MinDescriptionLength)
            throw new BusinessRuleException("Paste the full job description, so the resume can be matched to it.");
        return (request.JobTitle.Trim(), request.CompanyName.Trim(), text.Trim());
    }

    private async Task<CustomizedResume> FindAsync(int userId, int id, CancellationToken ct) =>
        await tailored.GetAsync(userId, id, ct) ?? throw new NotFoundException("Customized resume not found.");

    private static TailoredDocument ReadDocument(CustomizedResume item) => JsonSerializer.Deserialize<TailoredDocument>(item.ContentJson!)!;

    private static TailoredResumeDto ToDto(CustomizedResume i) => new(
        i.Id, i.JobId, i.TargetJobTitle, i.TargetCompanyName, i.Status, i.CreatedAtUtc,
        i.MatchingSkills, i.MissingSkills, i.Resume.ExtractedText ?? "", ReadDocument(i));
}
