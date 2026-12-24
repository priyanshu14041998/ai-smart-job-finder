using System.Net;
using System.Text;
using JobFinder.Domain.Enums;
using JobFinder.Infrastructure.Jobs;

namespace JobFinder.Tests;

/// <summary>Uses canned responses in each site's documented format; nothing is sent over the network.</summary>
public class JobBoardClientTests
{
    private static readonly HashSet<string> Nothing = [];

    [Fact]
    public async Task Greenhouse_keeps_indian_it_jobs_and_turns_html_into_text()
    {
        var http = Stub(("/v1/boards/acme/jobs?content=true", """
            {"jobs":[
              {"id":1,"title":"Backend Engineer","absolute_url":"https://acme.test/1","location":{"name":"Bangalore (Hybrid)"},
               "first_published":"2026-12-01T10:00:00+05:30","content":"&lt;p&gt;Use C# &amp;amp; SQL&lt;/p&gt;&lt;ul&gt;&lt;li&gt;3+ years&lt;/li&gt;&lt;/ul&gt;&lt;script&gt;alert(1)&lt;/script&gt;"},
              {"id":2,"title":"Backend Engineer","absolute_url":"https://acme.test/2","location":{"name":"Berlin"},"content":""},
              {"id":3,"title":"Sales Manager","absolute_url":"https://acme.test/3","location":{"name":"Pune"},"content":""}]}
            """));

        var job = Assert.Single(await new GreenhouseClient(http).GetJobsAsync("acme", Nothing, default));

        Assert.Equal(("1", "Bengaluru", WorkMode.Hybrid), (job.ExternalId, job.Location, job.WorkMode));
        Assert.Equal(new DateTime(2026, 12, 1, 4, 30, 0), job.PostedAtUtc);
        Assert.Contains("Use C# & SQL", job.Description);
        Assert.Contains("• 3+ years", job.Description);
        Assert.DoesNotContain("alert", job.Description);
    }

    [Fact]
    public async Task Lever_reads_lists_and_the_country_code()
    {
        var http = Stub(("/v0/postings/acme?mode=json", """
            [{"id":"a","text":"QA Engineer","hostedUrl":"https://jobs.lever.co/acme/a","country":"IN","workplaceType":"remote","createdAt":1764547200000,
              "categories":{"location":"Anywhere","commitment":"Full-time"},"description":"<div>Hello</div>",
              "lists":[{"text":"Needs","content":"<li>Selenium</li>"}],"additional":""}]
            """));

        var job = Assert.Single(await new LeverClient(http).GetJobsAsync("acme", Nothing, default));

        Assert.Equal(("India", WorkMode.Remote, EmploymentType.FullTime), (job.Location, job.WorkMode, job.EmploymentType));
        Assert.Contains("• Selenium", job.Description);
    }

    [Fact]
    public async Task SmartRecruiters_fetches_details_only_for_new_jobs()
    {
        // The details of job "old" are not stubbed, so asking for them would fail.
        var http = Stub(
            ("/v1/companies/acme/postings?country=in&limit=100&offset=0", """
                {"totalFound":2,"content":[
                  {"id":"old","name":"Data Engineer","releasedDate":"2026-12-01T00:00:00Z","location":{"city":"Pune"}},
                  {"id":"new","name":"Java Developer","releasedDate":"2026-12-02T00:00:00Z","location":{"city":"Smallville","remote":true}}]}
                """),
            ("/v1/companies/acme/postings/new", """
                {"postingUrl":"https://jobs.test/new","jobAd":{"sections":{"jobDescription":{"title":"Job","text":"<p>Java work</p>"}}}}
                """));

        var jobs = await new SmartRecruitersClient(http).GetJobsAsync("acme", new HashSet<string> { "old" }, default);

        Assert.Null(jobs.Single(j => j.ExternalId == "old").Description);
        var added = jobs.Single(j => j.ExternalId == "new");
        Assert.Equal(("India", WorkMode.Remote, "https://jobs.test/new"), (added.Location, added.WorkMode, added.ApplyUrl));
        Assert.Contains("Java work", added.Description);
    }

    private static HttpClient Stub(params (string PathAndQuery, string Body)[] answers) => new(new StubHandler(answers.ToDictionary(a => a.PathAndQuery, a => a.Body)));

    private class StubHandler(Dictionary<string, string> answers) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(answers.TryGetValue(request.RequestUri!.PathAndQuery, out var body)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
    }
}
