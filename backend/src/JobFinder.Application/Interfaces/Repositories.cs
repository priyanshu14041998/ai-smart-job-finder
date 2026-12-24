using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(T entity);
    void Remove(T entity);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailWithRolesAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdWithRolesAsync(int id, CancellationToken ct = default);
    Task<User?> GetWithPreferencesAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<bool> IsActiveAsync(int id, CancellationToken ct = default);
    Task<PagedResult<UserListItemDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default);
}

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
}

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    /// <summary>Loads the token together with its user and the user's roles.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task RevokeAllForUserAsync(int userId, DateTime utcNow, CancellationToken ct = default);
}

public interface IResumeRepository : IRepository<Resume>
{
    Task<List<ResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default);
    Task<int> CountAsync(int userId, CancellationToken ct = default);
    /// <summary>The most recently uploaded resume with its latest analysis.</summary>
    Task<Resume?> GetLatestAsync(int userId, CancellationToken ct = default);
    Task<Resume?> GetWithLatestAnalysisAsync(int userId, int resumeId, CancellationToken ct = default);
}

public interface IAdminStatsRepository
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}

public interface IUnitOfWork
{
    /// <exception cref="ConflictException">A unique constraint was violated.</exception>
    Task SaveChangesAsync(CancellationToken ct = default);
}
