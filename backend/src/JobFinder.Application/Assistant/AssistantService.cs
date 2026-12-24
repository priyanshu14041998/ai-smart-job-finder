using System.ComponentModel.DataAnnotations;
using System.Text;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Assistant;

public record ChatRequest(Guid? ConversationId, int? JobId, [Required, StringLength(2000)] string Message);
public record ChatMessageDto(AiMessageRole Role, string Content, DateTime CreatedAtUtc);
public record ConversationDto(Guid ConversationId, IReadOnlyList<ChatMessageDto> Messages);
public record ConversationSummaryDto(Guid ConversationId, AiConversationPurpose Purpose, string FirstMessage, DateTime StartedAtUtc);

public interface IConversationRepository
{
    Task<List<AiConversationHistory>> GetAsync(int userId, Guid conversationId, CancellationToken ct = default);
    Task<List<ConversationSummaryDto>> ListAsync(int userId, CancellationToken ct = default);
    void Add(AiConversationHistory message);
}

public interface ICareerAssistant
{
    /// <param name="context">The user's resume and the job in question.</param>
    /// <param name="messages">The conversation so far, ending with the user's new message.</param>
    Task<string> ReplyAsync(string context, IReadOnlyList<ChatMessageDto> messages, CancellationToken ct = default);
}

public interface IAssistantService
{
    Task<IReadOnlyList<ConversationSummaryDto>> ListAsync(int userId, CancellationToken ct = default);
    Task<ConversationDto> GetAsync(int userId, Guid conversationId, CancellationToken ct = default);
    Task<ConversationDto> SendAsync(int userId, ChatRequest request, CancellationToken ct = default);
}

/// <summary>Chat about the user's resume and jobs, including interview preparation for a certain job.</summary>
public class AssistantService(
    IConversationRepository conversations, IResumeRepository resumes, IJobRepository jobs,
    ICareerAssistant assistant, IUnitOfWork unitOfWork, TimeProvider clock) : IAssistantService
{
    private const int MaxMessagesSent = 20;

    public async Task<IReadOnlyList<ConversationSummaryDto>> ListAsync(int userId, CancellationToken ct = default) =>
        await conversations.ListAsync(userId, ct);

    public async Task<ConversationDto> GetAsync(int userId, Guid conversationId, CancellationToken ct = default)
    {
        var messages = await conversations.GetAsync(userId, conversationId, ct);
        if (messages.Count == 0) throw new NotFoundException("Conversation not found.");
        return new ConversationDto(conversationId, ToDtos(messages));
    }

    public async Task<ConversationDto> SendAsync(int userId, ChatRequest request, CancellationToken ct = default)
    {
        var id = request.ConversationId ?? Guid.NewGuid();
        var history = request.ConversationId is null ? [] : await conversations.GetAsync(userId, id, ct);
        if (request.ConversationId is not null && history.Count == 0) throw new NotFoundException("Conversation not found.");

        var question = NewMessage(AiMessageRole.User, request.Message.Trim());
        var context = await BuildContextAsync(userId, request.JobId, ct);
        var reply = await assistant.ReplyAsync(context, [.. ToDtos([.. history, question]).TakeLast(MaxMessagesSent)], ct);

        // Stored together after the reply, so a failed request leaves no unanswered question behind.
        var answer = NewMessage(AiMessageRole.Assistant, reply);
        conversations.Add(question);
        conversations.Add(answer);
        await unitOfWork.SaveChangesAsync(ct);
        return new ConversationDto(id, ToDtos([.. history, question, answer]));

        AiConversationHistory NewMessage(AiMessageRole role, string content) => new()
        {
            UserId = userId, ConversationId = id, Role = role, Content = content, CreatedAtUtc = clock.GetUtcNow().UtcDateTime,
            Purpose = request.JobId is null ? AiConversationPurpose.General : AiConversationPurpose.InterviewPreparation,
        };
    }

    private async Task<string> BuildContextAsync(int userId, int? jobId, CancellationToken ct)
    {
        var context = new StringBuilder();
        var resume = await resumes.GetLatestAsync(userId, ct);
        context.AppendLine($"<resume>\n{resume?.ExtractedText ?? "The user has not uploaded a resume."}\n</resume>");
        if (jobId is { } id)
        {
            var job = (await jobs.GetJobsAsync(userId, [id], ct)).SingleOrDefault() ?? throw new NotFoundException("Job not found.");
            context.AppendLine($"<job>\n{job.Title} at {job.CompanyName}\n{await jobs.GetDescriptionAsync(id, ct)}\n</job>");
        }
        return context.ToString();
    }

    private static List<ChatMessageDto> ToDtos(IEnumerable<AiConversationHistory> messages) =>
        [.. messages.Select(m => new ChatMessageDto(m.Role, m.Content, m.CreatedAtUtc))];
}
