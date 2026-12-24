using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Infrastructure.Persistence.Repositories;

public class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected AppDbContext Db { get; } = db;

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) => await Db.Set<T>().FindAsync([id], ct);
    public void Add(T entity) => Db.Set<T>().Add(entity);
    public void Remove(T entity) => Db.Set<T>().Remove(entity);
}

public class UserRepository(AppDbContext db) : Repository<User>(db), IUserRepository
{
    private IQueryable<User> WithRoles => Db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

    public Task<User?> GetByEmailWithRolesAsync(string email, CancellationToken ct = default) =>
        WithRoles.SingleOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByIdWithRolesAsync(int id, CancellationToken ct = default) =>
        WithRoles.SingleOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetWithPreferencesAsync(int id, CancellationToken ct = default) =>
        Db.Users.Include(u => u.Profile).Include(u => u.Preference).SingleOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        Db.Users.AnyAsync(u => u.Email == email, ct);

    public Task<bool> IsActiveAsync(int id, CancellationToken ct = default) =>
        Db.Users.AnyAsync(u => u.Id == id && u.IsActive, ct);

    public async Task<PagedResult<UserListItemDto>> SearchAsync(
        string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = Db.Users.AsNoTracking();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAtUtc).ThenByDescending(u => u.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(u => new UserListItemDto(
                u.Id, u.FullName, u.Email, u.IsActive,
                u.UserRoles.Select(ur => ur.Role.Name).OrderBy(n => n).ToList(),
                u.CreatedAtUtc, u.LastLoginAtUtc))
            .ToListAsync(ct);

        return new PagedResult<UserListItemDto>(items, page, pageSize, total);
    }
}

public class RoleRepository(AppDbContext db) : Repository<Role>(db), IRoleRepository
{
    public Task<Role?> GetByNameAsync(string name, CancellationToken ct = default) =>
        Db.Roles.SingleOrDefaultAsync(r => r.Name == name, ct);
}

public class RefreshTokenRepository(AppDbContext db) : Repository<RefreshToken>(db), IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default) =>
        Db.RefreshTokens
            .Include(t => t.User).ThenInclude(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .SingleOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public Task RevokeAllForUserAsync(int userId, DateTime utcNow, CancellationToken ct = default) =>
        Db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, utcNow), ct);
}

public class ResumeRepository(AppDbContext db) : Repository<Resume>(db), IResumeRepository
{
    public Task<List<ResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default) =>
        Db.Resumes
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Id)
            .Select(r => new ResumeSummaryDto(
                r.Id, r.OriginalFileName, r.FileSizeBytes, r.Status, r.CreatedAtUtc,
                r.Analyses.OrderByDescending(a => a.Id).Select(a => (int?)a.OverallScore).FirstOrDefault()))
            .ToListAsync(ct);

    public Task<int> CountAsync(int userId, CancellationToken ct = default) =>
        Db.Resumes.CountAsync(r => r.UserId == userId, ct);

    public Task<Resume?> GetLatestAsync(int userId, CancellationToken ct = default) =>
        Db.Resumes
            .Include(r => r.Analyses.OrderByDescending(a => a.Id).Take(1))
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Id)
            .FirstOrDefaultAsync(ct);

    public Task<Resume?> GetWithLatestAnalysisAsync(int userId, int resumeId, CancellationToken ct = default) =>
        Db.Resumes
            .Include(r => r.Analyses.OrderByDescending(a => a.Id).Take(1))
            .SingleOrDefaultAsync(r => r.Id == resumeId && r.UserId == userId, ct);
}

public class AdminStatsRepository(AppDbContext db) : IAdminStatsRepository
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default) =>
        (await db.Database
            .SqlQuery<DashboardSummaryDto>($"EXEC dbo.usp_GetAdminDashboardSummary")
            .ToListAsync(ct)).Single();
}
