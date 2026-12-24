using JobFinder.Application.Resumes;

namespace JobFinder.Application.Interfaces;

public interface IFileStorage
{
    Task SaveAsync(string storedName, byte[] content, CancellationToken ct = default);
    Stream OpenRead(string storedName);
    void Delete(string storedName);
}

public interface IResumeTextExtractor
{
    /// <exception cref="Common.BusinessRuleException">The file is damaged, protected or not really of this type.</exception>
    string Extract(byte[] content, ResumeFileType type);
}

public interface IResumeAnalyzer
{
    bool IsConfigured { get; }

    /// <exception cref="Common.ServiceUnavailableException">The AI service is not configured or did not answer usefully.</exception>
    Task<ResumeAnalysisResult> AnalyzeAsync(string resumeText, CancellationToken ct = default);
}
