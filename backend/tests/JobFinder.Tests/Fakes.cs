using JobFinder.Application.Assistant;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Tailoring;
using JobFinder.Domain.Constants;
using JobFinder.Infrastructure.Jobs;

namespace JobFinder.Tests;

/// <summary>Stands in for all Greenhouse boards. Boards that are not listed are empty; a null board fails.</summary>
public class FakeJobBoard : IJobBoardClient
{
    public Dictionary<string, List<ImportedJob>?> Boards { get; } = [];
    public string SourceName => JobSourceNames.Greenhouse;

    public Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct) =>
        Task.FromResult(Boards.TryGetValue(boardToken, out var jobs) ? jobs ?? throw new HttpRequestException("down") : []);

    public static ImportedJob Job(string id, string title, string description, string location = "Pune", int daysOld = 0) => new(
        id, title, location, $"https://example.com/{id}", new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc).AddDays(-daysOld), null, null, description);
}

public class FakeJobAggregator : IJobAggregatorClient
{
    /// <summary>Null makes the site unreachable.</summary>
    public List<AggregatedJob>? Jobs { get; set; } = [];
    public string SourceName { get; set; } = JobSourceNames.Himalayas;
    public TimeSpan MinInterval { get; set; }
    public Task<List<AggregatedJob>> GetJobsAsync(CancellationToken ct) => Task.FromResult(Jobs ?? throw new HttpRequestException("down"));
}

/// <summary>Mixes true statements with invented ones, as a careless AI would.</summary>
public class FakeResumeTailor : IResumeTailor
{
    public const string Question = "Have you used Docker?";

    public Task<TailoredDraft> TailorAsync(TailoringInput input, CancellationToken ct = default) => Task.FromResult(new TailoredDraft(
        new ResumeContent(
            "Asha Verma", "Software Engineer", ["asha.verma@example.com", "+91 90000 00000"],
            "Software engineer with 12 years of experience.",
            ["C#", "Docker", "Kubernetes"],
            [
                new("Software Engineer", "Contoso Ltd", "Jan 2022 - Dec 2024",
                    ["Built REST APIs for an order management system used by 40 stores.", "Cut costs by 35%.", "Deployed with Docker."]),
                new("Architect", "Google", "2019 - 2021", []),
            ],
            [], [new("B.Tech Computer Science", "Pune University", "2021", [])], ["AWS Solutions Architect"]),
        ["Moved C# to the top"], [Question]));
}

public class FakeCareerAssistant : ICareerAssistant
{
    public Task<string> ReplyAsync(string context, IReadOnlyList<ChatMessageDto> messages, CancellationToken ct = default) =>
        Task.FromResult($"Reply to {messages.Count}: {messages[^1].Content} | {context}");
}
