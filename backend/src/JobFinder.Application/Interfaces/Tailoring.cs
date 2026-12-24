using JobFinder.Application.Tailoring;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Interfaces;

public record TailoringInput(
    string ResumeText, string JobTitle, string CompanyName, string JobDescription, IReadOnlyList<AnsweredQuestion> Answers);

public interface IResumeTailor
{
    /// <exception cref="Common.ServiceUnavailableException">The AI service is not configured or did not answer usefully.</exception>
    Task<TailoredDraft> TailorAsync(TailoringInput input, CancellationToken ct = default);
}

public interface IResumePdfRenderer
{
    byte[] Render(ResumeContent content);
}

public interface ITailoredResumeRepository : IRepository<CustomizedResume>
{
    Task<List<TailoredResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default);

    /// <summary>Includes the original resume.</summary>
    Task<CustomizedResume?> GetAsync(int userId, int id, CancellationToken ct = default);
}
