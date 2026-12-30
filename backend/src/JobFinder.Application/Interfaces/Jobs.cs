using JobFinder.Application.Jobs;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Interfaces;

public interface IJobRepository : IRepository<Job>
{
    /// <summary>All jobs that pass the filters, newest first.</summary>
    Task<List<JobRankingRow>> GetRankingRowsAsync(int userId, JobQuery query, CancellationToken ct = default);
    Task<List<JobDto>> GetJobsAsync(int userId, IReadOnlyCollection<int> jobIds, CancellationToken ct = default);
    Task<List<OptionDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Dictionary<int, string>> GetTitlesAsync(IReadOnlyCollection<int> jobIds, CancellationToken ct = default);
    Task<string?> GetDescriptionAsync(int jobId, CancellationToken ct = default);
    Task<JobFiltersDto> GetFiltersAsync(int userId, CancellationToken ct = default);
    Task<List<CompanyInfo>> GetCompaniesAsync(CancellationToken ct = default);
    Task<DateTime?> GetLastUpdatedAsync(CancellationToken ct = default);

    Task LogSearchAsync(int userId, string query, DateTime utcNow, CancellationToken ct = default);
    Task<List<string>> GetRecentSearchesAsync(int userId, CancellationToken ct = default);

    Task<SavedJob?> FindSavedAsync(int userId, int jobId, CancellationToken ct = default);
    Task<AppliedJob?> FindAppliedAsync(int userId, int jobId, CancellationToken ct = default);
    void Add(SavedJob saved);
    void Remove(SavedJob saved);
    void Add(AppliedJob applied);
    void Remove(AppliedJob applied);
    Task<int> CountSavedAsync(int userId, CancellationToken ct = default);
    Task<List<ApplicationCountDto>> CountApplicationsAsync(int userId, CancellationToken ct = default);
}

/// <summary>Refreshes the job listings from the companies' official career pages.</summary>
public interface IJobSyncService
{
    /// <exception cref="Common.ConflictException">A refresh is already running.</exception>
    Task<JobSyncResult> SyncAsync(CancellationToken ct = default);
}
