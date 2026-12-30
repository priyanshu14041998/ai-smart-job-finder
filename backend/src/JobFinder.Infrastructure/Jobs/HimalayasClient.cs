using System.Net;
using System.Net.Http.Json;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Constants;
using JobFinder.Domain.Enums;

namespace JobFinder.Infrastructure.Jobs;

public record AggregatedJob(string CompanyName, string? CompanyUrl, ImportedJob Job);

/// <summary>Reads a site that lists the jobs of many companies. Returns only IT jobs open to people in India.</summary>
public interface IJobAggregatorClient
{
    string SourceName { get; }

    /// <summary>For sites that limit the requests per day: earlier refreshes leave their jobs as they are.</summary>
    TimeSpan MinInterval => TimeSpan.Zero;

    /// <summary>The complete list, or an exception: jobs that are missing from it are closed.</summary>
    Task<List<AggregatedJob>> GetJobsAsync(CancellationToken ct);
}

/// <summary>
/// https://himalayas.app/api. Its terms (https://himalayas.app/terms, clause 113) allow showing the jobs here if every
/// apply button uses their link unchanged, Himalayas is named with a link, and expired jobs are removed.
/// They must not be passed on to other job sites or published as JobPosting data.
/// </summary>
public class HimalayasClient(HttpClient http, TimeProvider clock) : IJobAggregatorClient
{
    private const string India = "India";
    private const int ParallelRequests = 2;
    private const int MaxPages = 600;
    private const int MaxAttempts = 4;

    /// <summary>Jobs open to dozens of countries are mostly small online tasks rather than positions.</summary>
    private const int MaxCountries = 5;

    public string SourceName => JobSourceNames.Himalayas;

    public async Task<List<AggregatedJob>> GetJobsAsync(CancellationToken ct)
    {
        var postings = new Dictionary<string, Posting>();
        for (var page = 1; page <= MaxPages; page += ParallelRequests)
        {
            var pages = await Task.WhenAll(Enumerable.Range(page, ParallelRequests).Select(p => GetPageAsync(p, ct)));
            foreach (var posting in pages.SelectMany(p => p)) postings.TryAdd(posting.Guid, posting);
            if (pages.Any(p => p.Count == 0)) break; // Short pages are normal; only an empty one is the end.
        }

        var now = clock.GetUtcNow();
        return [.. from job in postings.Values
                   where job.LocationRestrictions is { Count: > 0 and <= MaxCountries } countries && countries.Contains(India)
                       && JobTextParser.IsItRole(job.Title) && !string.IsNullOrWhiteSpace(job.CompanyName)
                       && (job.ExpiryDate is null || DateTimeOffset.FromUnixTimeSeconds(job.ExpiryDate.Value) > now)
                   select new AggregatedJob(job.CompanyName.Trim(), $"https://himalayas.app/companies/{job.CompanySlug}", new ImportedJob(
                       ExternalId(job.Guid), WebUtility.HtmlDecode(job.Title).Trim(), JobTextParser.IndianLocation(job.Title) ?? India, job.ApplicationLink,
                       job.PubDate is { } date ? DateTimeOffset.FromUnixTimeSeconds(date).UtcDateTime : null,
                       WorkMode.Remote, BoardText.EmploymentFrom(job.EmploymentType), BoardText.FromHtml(job.Description ?? "")))];
    }

    private async Task<List<Posting>> GetPageAsync(int page, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            using var response = await http.GetAsync(
                $"https://himalayas.app/jobs/api/search?country=IN&exclude_worldwide=true&ai_training=hide&page={page}", ct);
            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt < MaxAttempts)
            {
                await Task.Delay(response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(20 * attempt), clock, ct);
                continue;
            }
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<Page>(BoardJson.CamelOptions, ct))!.Jobs;
        }
    }

    /// <summary>The guid is the job's address; its end is unique and fits the column.</summary>
    private static string ExternalId(string guid)
    {
        var id = guid.Replace("https://himalayas.app/companies/", "");
        return id.Length <= 200 ? id : id[^200..];
    }

    private record Page(List<Posting> Jobs);
    private record Posting(string Guid, string Title, string CompanyName, string? CompanySlug, string ApplicationLink, string? EmploymentType,
        List<string>? LocationRestrictions, long? PubDate, long? ExpiryDate, string? Description);
}
