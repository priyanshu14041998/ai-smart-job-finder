using JobFinder.API.Extensions;
using JobFinder.Application.Assistant;
using JobFinder.Application.Tailoring;
using JobFinder.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobFinder.API.Controllers;

[ApiController]
[Route("api/tailored-resumes")]
[Authorize(Roles = RoleNames.User)]
public class TailoredResumesController(ITailoringService tailoring) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TailoredResumeSummaryDto>>> List(CancellationToken ct) => await tailoring.ListAsync(User.GetUserId(), ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TailoredResumeDto>> Get(int id, CancellationToken ct) => await tailoring.GetAsync(User.GetUserId(), id, ct);

    [HttpPost]
    [EnableRateLimiting(RateLimitingExtensions.AiPolicy)]
    public async Task<ActionResult<TailoredResumeDto>> Create(CreateTailoredResumeRequest request, CancellationToken ct)
    {
        var created = await tailoring.CreateAsync(User.GetUserId(), request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPost("{id:int}/answers")]
    [EnableRateLimiting(RateLimitingExtensions.AiPolicy)]
    public async Task<ActionResult<TailoredResumeDto>> Answer(int id, AnswerQuestionsRequest request, CancellationToken ct) =>
        await tailoring.AnswerAsync(User.GetUserId(), id, request, ct);

    /// <summary>The candidate declares that everything in the resume is true. Required before the PDF can be downloaded.</summary>
    [HttpPost("{id:int}/confirm")]
    public async Task<ActionResult<TailoredResumeDto>> Confirm(int id, CancellationToken ct) => await tailoring.ConfirmAsync(User.GetUserId(), id, ct);

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> Pdf(int id, CancellationToken ct)
    {
        var (pdf, fileName) = await tailoring.GetPdfAsync(User.GetUserId(), id, ct);
        return File(pdf, "application/pdf", fileName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await tailoring.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}

[ApiController]
[Route("api/assistant/conversations")]
[Authorize(Roles = RoleNames.User)]
public class AssistantController(IAssistantService assistant) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<ConversationSummaryDto>> List(CancellationToken ct) => await assistant.ListAsync(User.GetUserId(), ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationDto>> Get(Guid id, CancellationToken ct) => await assistant.GetAsync(User.GetUserId(), id, ct);

    /// <summary>Sends a message. Without a conversationId a new conversation starts.</summary>
    [HttpPost]
    [EnableRateLimiting(RateLimitingExtensions.AiPolicy)]
    public async Task<ActionResult<ConversationDto>> Send(ChatRequest request, CancellationToken ct) => await assistant.SendAsync(User.GetUserId(), request, ct);
}
