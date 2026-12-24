using JobFinder.API.Extensions;
using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobFinder.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminController(IAdminService admin) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> Dashboard(CancellationToken ct) => await admin.GetSummaryAsync(ct);

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<UserListItemDto>>> Users([FromQuery] UserSearchQuery query, CancellationToken ct) =>
        await admin.SearchUsersAsync(query, ct);

    [HttpPatch("users/{id:int}/status")]
    public async Task<IActionResult> SetUserStatus(int id, SetUserStatusRequest request, CancellationToken ct)
    {
        await admin.SetUserStatusAsync(id, request.IsActive!.Value, User.GetUserId(), ct);
        return NoContent();
    }
}
