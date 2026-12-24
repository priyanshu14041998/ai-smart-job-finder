using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;

namespace JobFinder.Application.Admin;

public interface IAdminService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
    Task<PagedResult<UserListItemDto>> SearchUsersAsync(UserSearchQuery query, CancellationToken ct = default);
    Task SetUserStatusAsync(int userId, bool isActive, int actingAdminId, CancellationToken ct = default);
}

public class AdminService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IAdminStatsRepository stats,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IAdminService
{
    public Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default) => stats.GetSummaryAsync(ct);

    public Task<PagedResult<UserListItemDto>> SearchUsersAsync(UserSearchQuery query, CancellationToken ct = default) =>
        users.SearchAsync(query.Search?.Trim(), query.Page, query.PageSize, ct);

    public async Task SetUserStatusAsync(int userId, bool isActive, int actingAdminId, CancellationToken ct = default)
    {
        // Blocking self-deactivation also guarantees that at least one active admin remains.
        if (userId == actingAdminId && !isActive)
            throw new BusinessRuleException("You cannot deactivate your own account.");

        var user = await users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User not found.");
        user.IsActive = isActive;
        await unitOfWork.SaveChangesAsync(ct);

        if (!isActive)
            await refreshTokens.RevokeAllForUserAsync(userId, clock.GetUtcNow().UtcDateTime, ct);
    }
}
