using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

/// <summary>One message of an AI conversation; messages sharing a ConversationId form a thread.</summary>
public class AiConversationHistory
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid ConversationId { get; set; }
    public AiConversationPurpose Purpose { get; set; }
    public AiMessageRole Role { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
