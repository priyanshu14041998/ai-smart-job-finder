using System.Net.Http.Json;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Constants;
using JobFinder.Domain.Enums;

namespace JobFinder.Infrastructure.Jobs;

public record JoobleKey(string Value);

/// <summary>
/// https://in.jooble.org/api/about: a search over many job sites, offered for showing the results on one's own website.
/// A free key allows 100 requests a day, which all installations with the same key share.
/// It returns the best results of a search and a short preview of each job, never the full text.
/// </summary>
public class JoobleClient(HttpClient http, JoobleKey key, TimeProvider clock) : IJobAggregatorClient
{
    private const int ParallelRequests = 2;
    private const int ResultsPerRequest = 100; // For larger numbers it falls back to 30.
    private const int MaxAgeDays = 30;

    private static readonly string[] Roles =
    [
        "software engineer", "java developer", ".net developer", "python developer", "react developer", "full stack developer",
        "data engineer", "data analyst", "devops engineer", "qa engineer", "android developer", "software developer fresher",
    ];
    private static readonly string[] Cities = ["Bangalore", "Pune", "Hyderabad", "Chennai", "Mumbai", "Noida", "Gurgaon", "Delhi"];
    private static readonly string[] CityRoles = ["software engineer", "developer", "data"];

    /// <summary>36 requests, so that two installations can refresh once a day with one free key.</summary>
    public static readonly IReadOnlyList<(string Keywords, string Location)> Searches =
        [.. Roles.Select(r => (r, "India")), .. Cities.SelectMany(c => CityRoles.Select(r => (r, c)))];

    public string SourceName => JobSourceNames.Jooble;
    public TimeSpan MinInterval => TimeSpan.FromHours(23);

    public async Task<List<AggregatedJob>> GetJobsAsync(CancellationToken ct)
    {
        var postings = new List<Posting>();
        foreach (var batch in Searches.Chunk(ParallelRequests))
            postings.AddRange((await Task.WhenAll(batch.Select(s => SearchAsync(s.Keywords, s.Location, ct)))).SelectMany(p => p));

        var oldest = clock.GetUtcNow().UtcDateTime.AddDays(-MaxAgeDays);
        return [.. from job in postings
                   where job.Updated >= oldest && !string.IsNullOrWhiteSpace(job.Company) && !string.IsNullOrWhiteSpace(job.Snippet)
                   let title = BoardText.FromHtml(job.Title)
                   where JobTextParser.IsItRole(title)
                   let company = BoardText.FromHtml(job.Company!)
                   let isRemote = job.Location?.Contains("home", StringComparison.OrdinalIgnoreCase) == true
                       || job.Location?.Contains("remote", StringComparison.OrdinalIgnoreCase) == true
                   let location = JobTextParser.IndianLocation(job.Location)
                       ?? (isRemote || string.IsNullOrWhiteSpace(job.Location) ? "India" : job.Location.Trim())
                   orderby job.Updated descending
                   // Several job sites often carry the same job.
                   group new AggregatedJob(company, null, new ImportedJob(
                       job.Id.ToString(), title, location, job.Link, job.Updated, isRemote ? WorkMode.Remote : null,
                       BoardText.EmploymentFrom(job.Type), Describe(job)))
                       by (company.ToLowerInvariant(), title.ToLowerInvariant(), location) into same
                   select same.First()];
    }

    private async Task<List<Posting>> SearchAsync(string keywords, string location, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync(
            $"https://in.jooble.org/api/{key.Value}", new { keywords, location, page = "1", ResultOnPage = ResultsPerRequest }, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Page>(BoardJson.CamelOptions, ct))!.Jobs ?? [];
    }

    private static string Describe(Posting job)
    {
        var preview = BoardText.FromHtml(job.Snippet!);
        return string.IsNullOrWhiteSpace(job.Salary) ? preview : $"Salary: {job.Salary.Trim()}\n\n{preview}";
    }

    private record Page(List<Posting>? Jobs);
    private record Posting(long Id, string Title, string? Company, string? Location, string? Snippet, string? Salary, string? Type,
        string Link, DateTime Updated);
}
