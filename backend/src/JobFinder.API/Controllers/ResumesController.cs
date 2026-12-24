using JobFinder.API.Extensions;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobFinder.API.Controllers;

[ApiController]
[Route("api/resumes")]
[Authorize(Roles = RoleNames.User)]
public class ResumesController(IResumeService resumes) : ControllerBase
{
    // Slightly above the file limit, to leave room for the multipart wrapping.
    private const int MaxRequestBytes = ResumeService.MaxFileSizeBytes + 64 * 1024;

    [HttpGet]
    public async Task<ActionResult<ResumeListDto>> List(CancellationToken ct) =>
        await resumes.ListAsync(User.GetUserId(), ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResumeDetailDto>> Get(int id, CancellationToken ct) =>
        await resumes.GetAsync(User.GetUserId(), id, ct);

    [HttpPost]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<ActionResult<ResumeDetailDto>> Upload(IFormFile file, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, ct);
        var resume = await resumes.UploadAsync(User.GetUserId(), file.FileName, buffer.ToArray(), ct);
        return CreatedAtAction(nameof(Get), new { id = resume.Id }, resume);
    }

    /// <summary>Runs the AI analysis and returns the resume with the new result. Can take up to a minute.</summary>
    [HttpPost("{id:int}/analyze")]
    [EnableRateLimiting(RateLimitingExtensions.AiPolicy)]
    public async Task<ActionResult<ResumeDetailDto>> Analyze(int id, CancellationToken ct) =>
        await resumes.AnalyzeAsync(User.GetUserId(), id, ct);

    [HttpGet("{id:int}/file")]
    public async Task<IActionResult> Download(int id, CancellationToken ct)
    {
        var file = await resumes.OpenFileAsync(User.GetUserId(), id, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await resumes.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}
