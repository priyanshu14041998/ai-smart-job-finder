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

    [Fact]
    public async Task Ashby_reads_all_locations_and_skips_unlisted_jobs()
    {
        var http = Stub(("/posting-api/job-board/acme", """
            {"apiVersion":"1","jobs":[
              {"id":"a","title":"Platform Engineer","employmentType":"FullTime","location":"London","secondaryLocations":[{"location":"Bangalore"}],
               "publishedAt":"2026-12-21T10:58:29.159+00:00","isListed":true,"isRemote":false,"workplaceType":"Hybrid",
               "jobUrl":"https://jobs.ashbyhq.com/acme/a","descriptionHtml":"<p>Go &amp; SQL</p><ul><li>4+ years</li></ul>"},
              {"id":"b","title":"Data Engineer","location":"HQ","address":{"postalAddress":{"addressCountry":"India"}},"isListed":true,"isRemote":true,
               "workplaceType":null,"jobUrl":"https://jobs.ashbyhq.com/acme/b","descriptionHtml":"<p>Spark</p>"},
              {"id":"c","title":"Data Engineer","location":"Pune","isListed":false,"jobUrl":"https://jobs.ashbyhq.com/acme/c","descriptionHtml":"x"},
              {"id":"d","title":"Data Engineer","location":"Berlin","isListed":true,"jobUrl":"https://jobs.ashbyhq.com/acme/d","descriptionHtml":"x"}]}
            """));

        var jobs = await new AshbyClient(http).GetJobsAsync("acme", Nothing, default);

        Assert.Equal(["a", "b"], jobs.Select(j => j.ExternalId));
        Assert.Equal(("Bengaluru", WorkMode.Hybrid, EmploymentType.FullTime), (jobs[0].Location, jobs[0].WorkMode, jobs[0].EmploymentType));
        Assert.Contains("• 4+ years", jobs[0].Description);
        Assert.Equal(("India", WorkMode.Remote), (jobs[1].Location, jobs[1].WorkMode));
    }

    [Fact]
    public async Task Himalayas_reads_every_page_and_keeps_current_indian_it_jobs()
    {
        const string url = "/jobs/api/search?country=IN&exclude_worldwide=true&ai_training=hide&page=";
        static string Job(string id, string title = "Java Developer", string countries = "\"India\"", long expires = 4102444800) => $$"""
            {"guid":"https://himalayas.app/companies/acme/jobs/{{id}}","title":"{{title}}","companyName":"Acme","companySlug":"acme","employmentType":"Contractor",
             "locationRestrictions":[{{countries}}],"pubDate":1798563758,"expiryDate":{{expires}},"description":"<p>Java &amp; SQL</p>",
             "applicationLink":"https://himalayas.app/companies/acme/jobs/{{id}}?utm_source=api"}
            """;
        var http = Stub(
            (url + 1, $$"""{"jobs":[{{Job("a")}},{{Job("sales", "Sales Manager")}},{{Job("old", expires: 1700000000)}}]}"""),
            (url + 2, $$"""{"jobs":[{{Job("a")}},{{Job("tasks", countries: "\"India\",\"A\",\"B\",\"C\",\"D\",\"E\"")}},{{Job("us", countries: "\"United States\"")}}]}"""),
            (url + 3, $$"""{"jobs":[{{Job("b", "QA Engineer - Pune")}}]}"""),
            (url + 4, """{"jobs":[]}"""));

        var jobs = await new HimalayasClient(http, TimeProvider.System).GetJobsAsync(default);

        Assert.Equal(["acme/jobs/a", "acme/jobs/b"], jobs.Select(j => j.Job.ExternalId));
        Assert.Equal(("Acme", "India", "Pune"), (jobs[0].CompanyName, jobs[0].Job.Location, jobs[1].Job.Location));
        Assert.Equal("https://himalayas.app/companies/acme/jobs/a?utm_source=api", jobs[0].Job.ApplyUrl);
        Assert.Equal((WorkMode.Remote, EmploymentType.Contract, "Java & SQL"), (jobs[0].Job.WorkMode, jobs[0].Job.EmploymentType, jobs[0].Job.Description));
    }

    [Fact]
    public async Task Jooble_keeps_recent_it_jobs_once_and_stays_within_the_daily_limit()
    {
        var recent = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-ddTHH:mm:ss.fffffff");
        string Job(long id, string title = "Java Developer", string company = "Acme", string location = "Bangalore", string? updated = null) => $$"""
            {"id":{{id}},"title":"{{title}}","company":"{{company}}","location":"{{location}}","snippet":"&nbsp;...<b>Java</b> &amp; SQL...&nbsp;",
             "salary":"Rs 3 - 6 lakhs p.a.","source":"x.com","type":"Full-time","link":"https://in.jooble.org/jdp/{{id}}","updated":"{{updated ?? recent}}"}
            """;
        var http = Stub(("/api/test-key", $$"""
            {"totalCount":6,"jobs":[{{Job(-8733477846317045204)}},{{Job(2, company: "ACME")}},{{Job(3, "Sales Manager")}},{{Job(4, company: "")}},
             {{Job(5, "QA Engineer", updated: "2020-01-01T00:00:00")}},{{Job(6, "QA Engineer", location: "work from home")}}]}
            """));

        var jobs = await new JoobleClient(http, new JoobleKey("test-key"), TimeProvider.System).GetJobsAsync(default);

        Assert.Equal(["-8733477846317045204", "6"], jobs.Select(j => j.Job.ExternalId));
        Assert.Equal(("Acme", "Bengaluru", EmploymentType.FullTime), (jobs[0].CompanyName, jobs[0].Job.Location, jobs[0].Job.EmploymentType));
        Assert.Equal("https://in.jooble.org/jdp/-8733477846317045204", jobs[0].Job.ApplyUrl);
        Assert.Equal("Salary: Rs 3 - 6 lakhs p.a.\n\n...Java & SQL...", jobs[0].Job.Description);
        Assert.Equal(("India", WorkMode.Remote), (jobs[1].Job.Location, jobs[1].Job.WorkMode));
        Assert.InRange(JoobleClient.Searches.Count, 1, 40); // Two installations share 100 requests a day.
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
