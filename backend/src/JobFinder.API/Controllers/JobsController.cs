using System.ComponentModel.DataAnnotations;
using JobFinder.API.Extensions;
using JobFinder.Application.Jobs;
using JobFinder.Application.Profile;
using JobFinder.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobFinder.API.Controllers;

[ApiController]
[Route("api/jobs")]
[Authorize(Roles = RoleNames.User)]
public class JobsController(IJobService jobs) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<JobPageDto>> Search([FromQuery] JobQuery query, CancellationToken ct) =>
        await jobs.SearchAsync(User.GetUserId(), query, ct);

    [HttpGet("filters")]
    public async Task<ActionResult<JobFiltersDto>> Filters(CancellationToken ct) => await jobs.GetFiltersAsync(User.GetUserId(), ct);

    /// <summary>Links that open the same search on job sites without a public API.</summary>
    [HttpGet("search-links")]
    public async Task<IReadOnlyList<SearchLinkDto>> SearchLinks(string? search, string? location, CancellationToken ct) =>
        await jobs.GetSearchLinksAsync(User.GetUserId(), search, location, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobDetailDto>> Get(int id, CancellationToken ct) => await jobs.GetAsync(User.GetUserId(), id, ct);

    [HttpPut("{id:int}/saved")]
    public async Task<IActionResult> Save(int id, CancellationToken ct)
    {
        await jobs.SetSavedAsync(User.GetUserId(), id, true, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/saved")]
    public async Task<IActionResult> Unsave(int id, CancellationToken ct)
    {
        await jobs.SetSavedAsync(User.GetUserId(), id, false, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/application")]
    public async Task<IActionResult> SetApplication(int id, SetApplicationRequest request, CancellationToken ct)
    {
        await jobs.SetApplicationAsync(User.GetUserId(), id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/application")]
    public async Task<IActionResult> RemoveApplication(int id, CancellationToken ct)
    {
        await jobs.RemoveApplicationAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}

[ApiController]
[Route("api/me")]
[Authorize(Roles = RoleNames.User)]
public class MeController(IJobService jobs, IProfileService profile) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<UserDashboardDto>> Dashboard(CancellationToken ct) => await jobs.GetDashboardAsync(User.GetUserId(), ct);

    [HttpGet("companies")]
    public async Task<ActionResult<CompanyRecommendationsDto>> Companies([StringLength(100)] string? location, CancellationToken ct) =>
        await jobs.RecommendCompaniesAsync(User.GetUserId(), location, ct);

    [HttpGet("preferences")]
    public async Task<ActionResult<PreferencesDto>> Preferences(CancellationToken ct) => await profile.GetAsync(User.GetUserId(), ct);

    [HttpPut("preferences")]
    public async Task<ActionResult<PreferencesDto>> UpdatePreferences(PreferencesDto preferences, CancellationToken ct) =>
        await profile.UpdateAsync(User.GetUserId(), preferences, ct);
}
