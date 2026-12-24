using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobFinder.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminCatalogController(IAdminCatalogService catalog, IJobSyncService sync) : ControllerBase
{
    [HttpGet("companies")]
    public async Task<ActionResult<PagedResult<AdminCompanyDto>>> Companies([FromQuery] AdminSearchQuery query, CancellationToken ct) =>
        await catalog.GetCompaniesAsync(query, ct);

    [HttpPost("companies")]
    public async Task<IActionResult> CreateCompany(SaveCompanyRequest request, CancellationToken ct)
    {
        await catalog.CreateCompanyAsync(request, ct);
        return NoContent();
    }

    [HttpPut("companies/{id:int}")]
    public async Task<IActionResult> UpdateCompany(int id, SaveCompanyRequest request, CancellationToken ct)
    {
        await catalog.UpdateCompanyAsync(id, request, ct);
        return NoContent();
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<AdminCategoryDto>>> Categories(CancellationToken ct) => await catalog.GetCategoriesAsync(ct);

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(SaveCategoryRequest request, CancellationToken ct)
    {
        await catalog.CreateCategoryAsync(request, ct);
        return NoContent();
    }

    [HttpPut("categories/{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, SaveCategoryRequest request, CancellationToken ct)
    {
        await catalog.UpdateCategoryAsync(id, request, ct);
        return NoContent();
    }

    [HttpGet("job-sources")]
    public async Task<ActionResult<List<AdminJobSourceDto>>> JobSources(CancellationToken ct) => await catalog.GetJobSourcesAsync(ct);

    [HttpPatch("job-sources/{id:int}")]
    public async Task<IActionResult> SetJobSource(int id, SetEnabledRequest request, CancellationToken ct)
    {
        await catalog.SetJobSourceEnabledAsync(id, request.IsEnabled!.Value, ct);
        return NoContent();
    }

    /// <summary>Refreshes all listings now. Takes a minute or two; it continues if the browser disconnects.</summary>
    [HttpPost("job-sources/sync")]
    public async Task<ActionResult<JobSyncResult>> Sync(IHostApplicationLifetime app) => await sync.SyncAsync(app.ApplicationStopping);

    [HttpGet("jobs")]
    public async Task<ActionResult<PagedResult<AdminJobDto>>> Jobs([FromQuery] AdminSearchQuery query, CancellationToken ct) =>
        await catalog.GetJobsAsync(query, ct);

    [HttpPost("jobs")]
    public async Task<IActionResult> CreateJob(CreateJobRequest request, CancellationToken ct)
    {
        await catalog.CreateJobAsync(request, ct);
        return NoContent();
    }

    [HttpPatch("jobs/{id:int}")]
    public async Task<IActionResult> SetJobHidden(int id, SetHiddenRequest request, CancellationToken ct)
    {
        await catalog.SetJobHiddenAsync(id, request.IsHidden!.Value, ct);
        return NoContent();
    }

    [HttpGet("resumes")]
    public async Task<ActionResult<PagedResult<AdminResumeDto>>> Resumes([FromQuery] AdminSearchQuery query, CancellationToken ct) =>
        await catalog.GetResumesAsync(query, ct);

    [HttpGet("resumes/{id:int}/file")]
    public async Task<IActionResult> ResumeFile(int id, CancellationToken ct)
    {
        var file = await catalog.OpenResumeAsync(id, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("reports")]
    public async Task<ActionResult<AdminReportsDto>> Reports(CancellationToken ct) => await catalog.GetReportsAsync(ct);
}
