using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using JobFinder.Application.Jobs;
using JobFinder.Domain.Constants;
using JobFinder.Domain.Enums;

namespace JobFinder.Infrastructure.Jobs;

/// <param name="Description">Null when the job is already known and its text was therefore not fetched again.</param>
public record ImportedJob(
    string ExternalId, string Title, string Location, string ApplyUrl, DateTime? PostedAtUtc,
    WorkMode? WorkMode, EmploymentType? EmploymentType, string? Description);

/// <summary>Reads one kind of public career-page API. Returns only IT jobs in India.</summary>
public interface IJobBoardClient
{
    string SourceName { get; }
    Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct);
}

/// <summary>https://developers.greenhouse.io/job-board.html</summary>
public class GreenhouseClient(HttpClient http) : IJobBoardClient
{
    public string SourceName => JobSourceNames.Greenhouse;

    public async Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct)
    {
        var board = await http.GetFromJsonAsync<Board>(
            $"https://boards-api.greenhouse.io/v1/boards/{Uri.EscapeDataString(boardToken)}/jobs?content=true", BoardJson.Options, ct);
        return [.. from job in board!.Jobs
                   let location = JobTextParser.IndianLocation(job.Location?.Name)
                   where location is not null && JobTextParser.IsItRole(job.Title)
                   select new ImportedJob(
                       job.Id.ToString(), job.Title.Trim(), location, job.AbsoluteUrl, (job.FirstPublished ?? job.UpdatedAt)?.UtcDateTime,
                       BoardText.WorkModeFrom(job.Location?.Name), null,
                       BoardText.FromHtml(WebUtility.HtmlDecode(job.Content ?? "")))]; // The HTML itself is entity-encoded.
    }

    private record Board(List<Posting> Jobs);
    private record Place(string? Name);
    private record Posting(long Id, string Title, string AbsoluteUrl, Place? Location, DateTimeOffset? FirstPublished, DateTimeOffset? UpdatedAt, string? Content);
}

/// <summary>https://github.com/lever/postings-api</summary>
public class LeverClient(HttpClient http) : IJobBoardClient
{
    public string SourceName => JobSourceNames.Lever;

    public async Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct)
    {
        var postings = await http.GetFromJsonAsync<List<Posting>>(
            $"https://api.lever.co/v0/postings/{Uri.EscapeDataString(boardToken)}?mode=json", BoardJson.CamelOptions, ct);
        return [.. from job in postings!
                   let places = string.Join(", ", job.Categories?.AllLocations ?? [job.Categories?.Location ?? ""])
                   let location = JobTextParser.IndianLocation(places) ?? (job.Country == "IN" ? "India" : null)
                   where location is not null && JobTextParser.IsItRole(job.Text)
                   select new ImportedJob(
                       job.Id, job.Text.Trim(), location, job.HostedUrl,
                       job.CreatedAt is { } ms ? DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime : null,
                       BoardText.WorkModeFrom(job.WorkplaceType), BoardText.EmploymentFrom(job.Categories?.Commitment),
                       BoardText.FromHtml(string.Concat(
                           [job.Description, .. (job.Lists ?? []).Select(l => $"<h3>{l.Text}</h3><ul>{l.Content}</ul>"), job.Additional])))];
    }

    private record CategoryInfo(string? Location, string? Commitment, List<string>? AllLocations);
    private record ListInfo(string? Text, string? Content);
    private record Posting(string Id, string Text, string HostedUrl, string? Country, string? WorkplaceType, long? CreatedAt,
        CategoryInfo? Categories, string? Description, List<ListInfo>? Lists, string? Additional);
}

/// <summary>https://developers.smartrecruiters.com/docs/posting-api</summary>
public class SmartRecruitersClient(HttpClient http) : IJobBoardClient
{
    private const int PageSize = 100;
    private const int MaxPages = 10;
    private const int MaxJobsPerCompany = 120;

    public string SourceName => JobSourceNames.SmartRecruiters;

    public async Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct)
    {
        var url = $"https://api.smartrecruiters.com/v1/companies/{Uri.EscapeDataString(boardToken)}/postings";
        var postings = new List<Posting>();
        for (var page = 0; page < MaxPages; page++)
        {
            var result = (await http.GetFromJsonAsync<Page>(
                $"{url}?country=in&limit={PageSize}&offset={page * PageSize}", BoardJson.CamelOptions, ct))!;
            postings.AddRange(result.Content);
            if (postings.Count >= result.TotalFound || result.Content.Count == 0) break;
        }

        var wanted = postings.DistinctBy(p => p.Id).Where(p => JobTextParser.IsItRole(p.Name))
            .OrderByDescending(p => p.ReleasedDate).Take(MaxJobsPerCompany);

        // The list has no descriptions. They need one request each, so only new jobs are fetched, a few at a time.
        var jobs = new List<ImportedJob>();
        foreach (var batch in wanted.Chunk(5))
            jobs.AddRange(await Task.WhenAll(batch.Select(async p =>
            {
                var details = knownIds.Contains(p.Id) ? null
                    : await http.GetFromJsonAsync<Details>($"{url}/{p.Id}", BoardJson.CamelOptions, ct);
                var sections = details?.JobAd?.Sections;
                return new ImportedJob(
                    p.Id, p.Name.Trim(), JobTextParser.IndianLocation(p.Location?.City) ?? "India",
                    details?.PostingUrl ?? $"https://jobs.smartrecruiters.com/{boardToken}/{p.Id}", p.ReleasedDate?.UtcDateTime,
                    p.Location switch { { Remote: true } => WorkMode.Remote, { Hybrid: true } => WorkMode.Hybrid, _ => null },
                    BoardText.EmploymentFrom(p.TypeOfEmployment?.Label),
                    details is null ? null : BoardText.FromHtml(string.Concat(
                        new[] { sections?.JobDescription, sections?.Qualifications, sections?.AdditionalInformation, sections?.CompanyDescription }
                            .Where(s => !string.IsNullOrWhiteSpace(s?.Text)).Select(s => $"<h3>{s!.Title}</h3>{s.Text}"))));
            })));
        return jobs;
    }

    private record Page(int TotalFound, List<Posting> Content);
    private record Place(string? City, bool? Remote, bool? Hybrid);
    private record Labeled(string? Label);
    private record Posting(string Id, string Name, DateTimeOffset? ReleasedDate, Place? Location, Labeled? TypeOfEmployment);
    private record Details(string? PostingUrl, JobAd? JobAd);
    private record JobAd(Sections? Sections);
    private record Section(string? Title, string? Text);
    private record Sections(Section? CompanyDescription, Section? JobDescription, Section? Qualifications, Section? AdditionalInformation);
}

/// <summary>https://developers.ashbyhq.com/docs/public-job-posting-api</summary>
public class AshbyClient(HttpClient http) : IJobBoardClient
{
    public string SourceName => JobSourceNames.Ashby;

    public async Task<List<ImportedJob>> GetJobsAsync(string boardToken, IReadOnlySet<string> knownIds, CancellationToken ct)
    {
        var board = await http.GetFromJsonAsync<Board>(
            $"https://api.ashbyhq.com/posting-api/job-board/{Uri.EscapeDataString(boardToken)}", BoardJson.CamelOptions, ct);
        return [.. from job in board!.Jobs
                   where job.IsListed != false && JobTextParser.IsItRole(job.Title)
                   let places = string.Join(", ", new[] { job.Location }.Concat((job.SecondaryLocations ?? []).Select(l => l.Location)))
                   let location = JobTextParser.IndianLocation(places) ?? JobTextParser.IndianLocation(job.Address?.PostalAddress?.AddressCountry)
                   where location is not null
                   select new ImportedJob(
                       job.Id, job.Title.Trim(), location, job.JobUrl, job.PublishedAt?.UtcDateTime,
                       job.IsRemote == true ? WorkMode.Remote : BoardText.WorkModeFrom(job.WorkplaceType),
                       BoardText.EmploymentFrom(job.EmploymentType), BoardText.FromHtml(job.DescriptionHtml ?? ""))];
    }

    private record Board(List<Posting> Jobs);
    private record Place(string? Location);
    private record PostalAddress(string? AddressCountry);
    private record Address(PostalAddress? PostalAddress);
    private record Posting(string Id, string Title, string JobUrl, string? Location, List<Place>? SecondaryLocations, Address? Address,
        string? WorkplaceType, bool? IsRemote, bool? IsListed, string? EmploymentType, DateTimeOffset? PublishedAt, string? DescriptionHtml);
}

internal static class BoardJson
{
    public static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    public static readonly JsonSerializerOptions CamelOptions = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };
}

internal static partial class BoardText
{
    /// <summary>Plain text keeps the paragraphs and bullets, and leaves no foreign HTML to sanitize in the browser.</summary>
    public static string FromHtml(string html)
    {
        var text = IgnoredElements().Replace(html, "");
        text = Whitespace().Replace(text, " ");
        text = ListItem().Replace(text, "\n• ");
        text = BlockEnd().Replace(text, "\n");
        text = AnyTag().Replace(text, "");
        text = WebUtility.HtmlDecode(text).Replace('\u00A0', ' ');
        text = string.Join('\n', text.Split('\n').Select(l => l.Trim()).Where(l => l != "•"));
        return BlankLines().Replace(text, "\n\n").Trim();
    }

    public static WorkMode? WorkModeFrom(string? text) => text?.ToLowerInvariant() switch
    {
        null => null,
        var t when t.Contains("remote") => WorkMode.Remote,
        var t when t.Contains("hybrid") => WorkMode.Hybrid,
        var t when t.Contains("onsite") || t.Contains("on-site") => WorkMode.OnSite,
        _ => null,
    };

    public static EmploymentType? EmploymentFrom(string? text) => text?.ToLowerInvariant() switch
    {
        null => null,
        var t when t.Contains("intern") => EmploymentType.Internship,
        var t when t.Contains("part") => EmploymentType.PartTime,
        var t when t.Contains("contract") || t.Contains("temporary") => EmploymentType.Contract,
        var t when t.Contains("full") || t.Contains("permanent") => EmploymentType.FullTime,
        _ => null,
    };

    [GeneratedRegex(@"<(script|style)\b.*?</\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline)] private static partial Regex IgnoredElements();
    [GeneratedRegex(@"\s+")] private static partial Regex Whitespace();
    [GeneratedRegex(@"<li\b[^>]*>", RegexOptions.IgnoreCase)] private static partial Regex ListItem();
    [GeneratedRegex(@"<br\s*/?>|</(p|div|h\d|ul|ol|tr)>|<(p|div|h\d)\b[^>]*>", RegexOptions.IgnoreCase)] private static partial Regex BlockEnd();
    [GeneratedRegex(@"<[^>]+>")] private static partial Regex AnyTag();
    [GeneratedRegex(@"\n{3,}")] private static partial Regex BlankLines();
}
