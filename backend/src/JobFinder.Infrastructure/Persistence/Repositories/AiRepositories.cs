using JobFinder.Application.Assistant;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Tailoring;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Infrastructure.Persistence.Repositories;

public class TailoredResumeRepository(AppDbContext db) : Repository<CustomizedResume>(db), ITailoredResumeRepository
{
    public Task<List<TailoredResumeSummaryDto>> ListAsync(int userId, CancellationToken ct = default) =>
        Db.CustomizedResumes.Where(c => c.Resume.UserId == userId).OrderByDescending(c => c.Id)
            .Select(c => new TailoredResumeSummaryDto(c.Id, c.JobId, c.TargetJobTitle, c.TargetCompanyName, c.Status, c.CreatedAtUtc))
            .ToListAsync(ct);

    public Task<CustomizedResume?> GetAsync(int userId, int id, CancellationToken ct = default) =>
        Db.CustomizedResumes.Include(c => c.Resume).SingleOrDefaultAsync(c => c.Id == id && c.Resume.UserId == userId, ct);
}

public class ConversationRepository(AppDbContext db) : IConversationRepository
{
    public Task<List<AiConversationHistory>> GetAsync(int userId, Guid conversationId, CancellationToken ct = default) =>
        db.AIConversationHistory.AsNoTracking()
            .Where(m => m.UserId == userId && m.ConversationId == conversationId).OrderBy(m => m.Id).ToListAsync(ct);

    public Task<List<ConversationSummaryDto>> ListAsync(int userId, CancellationToken ct = default) =>
        db.AIConversationHistory
            .Where(m => m.UserId == userId && m.Role == AiMessageRole.User
                && !db.AIConversationHistory.Any(e => e.ConversationId == m.ConversationId && e.Id < m.Id))
            .OrderByDescending(m => m.Id).Take(20)
            .Select(m => new ConversationSummaryDto(m.ConversationId, m.Purpose, m.Content, m.CreatedAtUtc))
            .ToListAsync(ct);

    public void Add(AiConversationHistory message) => db.AIConversationHistory.Add(message);
}
