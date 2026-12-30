using System.Net;
using System.Net.Http.Json;
using JobFinder.Application.Admin;
using JobFinder.Application.Common;
using JobFinder.Application.Jobs;
using JobFinder.Application.Profile;
using JobFinder.Domain.Enums;
using JobFinder.Infrastructure.Jobs;

namespace JobFinder.Tests;

public class JobFactory : ApiFactory, IAsyncLifetime
{
    async Task IAsyncLifetime.InitializeAsync()
    {
        await InitializeAsync();
        Board.Boards["okta"] =
        [
            FakeJobBoard.Job("net", ".NET Developer", "C#, ASP.NET Core and SQL Server. 2+ years. Bachelor's degree.", "Pune", daysOld: 5),
            FakeJobBoard.Job("java", "Java Developer", "Java, Spring Boot, Kafka and AWS. 8+ years.", "Chennai", daysOld: 1),
        ];
        await this.SyncAsync();
    }
}

public class JobTests(JobFactory factory) : IClassFixture<JobFactory>
{
    [Fact]
    public async Task After_a_resume_upload_the_best_matching_job_comes_first()
    {
        var client = await factory.SignUpWithResumeAsync();

        var page = await client.GetAsync<JobPageDto>("/api/jobs?companyId=13");

        Assert.True(page.HasResume);
        Assert.NotNull(page.LastUpdatedAtUtc);
        Assert.Equal([".NET Developer", "Java Developer"], page.Jobs.Items.Select(j => j.Title));
        var best = page.Jobs.Items[0];
        Assert.Equal(100, best.Match!.Skills);
        Assert.Equal(("Okta", "Greenhouse", "https://example.com/net", 2m), (best.CompanyName, best.SourceName, best.ApplyUrl, best.MinExperienceYears));
        Assert.True(best.Match.Overall > page.Jobs.Items[1].Match!.Overall);

        var newest = await client.GetAsync<JobPageDto>("/api/jobs?companyId=13&sort=Newest");
        Assert.Equal("Java Developer", newest.Jobs.Items[0].Title);
    }

    [Fact]
    public async Task Without_a_resume_jobs_are_listed_without_a_match()
    {
        var (client, _) = await factory.SignUpAsync();
        var page = await client.GetAsync<JobPageDto>("/api/jobs");
        Assert.False(page.HasResume);
        Assert.All(page.Jobs.Items, j => Assert.Null(j.Match));
        Assert.False((await client.GetAsync<CompanyRecommendationsDto>("/api/me/companies")).HasResume);
    }

    [Theory]
    [InlineData("search=java%20dev", "java")]
    [InlineData("skill=Kafka", "java")]
    [InlineData("location=Pune", "net")]
    [InlineData("maxExperience=3", "net")]
    [InlineData("search=kubernetes", null)]
    [InlineData("categoryId=5", null)]
    public async Task Filters_narrow_the_list(string filter, string? expected)
    {
        var (client, _) = await factory.SignUpAsync();
        var jobs = (await client.GetAsync<JobPageDto>($"/api/jobs?companyId=13&{filter}")).Jobs.Items;
        Assert.Equal(expected is null ? [] : [$"https://example.com/{expected}"], jobs.Select(j => j.ApplyUrl));
    }

    [Fact]
    public async Task Preferences_change_the_match()
    {
        var client = await factory.SignUpWithResumeAsync();
        var response = await client.PutAsJsonAsync("/api/me/preferences", new PreferencesDto(1, ["Backend Developer"], ["Chennai", " chennai "]));
        Assert.Equal(["Chennai"], (await response.ReadAsync<PreferencesDto>()).PreferredLocations);

        var match = (await FindAsync(client, "net")).Match!;

        Assert.Equal((75, 100, 0), (match.Experience, match.Education, match.Location));
        var links = await client.GetAsync<List<SearchLinkDto>>("/api/jobs/search-links");
        Assert.Contains(links, l => l.Url == "https://www.naukri.com/backend-developer-jobs-in-chennai");
        Assert.Contains(links, l => l is { Name: "Wellfound", ForStartups: true, Url: "https://wellfound.com/role/l/software-engineer/chennai" });

        links = await client.GetAsync<List<SearchLinkDto>>("/api/jobs/search-links?search=C%23%20developer&location=Bengaluru");
        Assert.Contains(links, l => l.Url == "https://in.indeed.com/jobs?q=C%23%20developer&l=Bengaluru");
        Assert.Contains(links, l => l.Url == "https://internshala.com/jobs/c-sharp-developer-jobs-in-bengaluru/");
        Assert.Contains(links, l => l.Url == "https://wellfound.com/role/l/software-engineer/bangalore");

        links = await client.GetAsync<List<SearchLinkDto>>("/api/jobs/search-links?search=tester&location=India");
        Assert.Contains(links, l => l.Url == "https://internshala.com/jobs/keywords-tester/");
    }

    [Fact]
    public async Task Saved_and_applied_jobs_are_tracked_per_user()
    {
        var client = await factory.SignUpWithResumeAsync();
        var (other, _) = await factory.SignUpAsync();
        var id = (await FindAsync(client, "java")).Id;

        for (var i = 0; i < 2; i++) // Repeating a request changes nothing.
            Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsync($"/api/jobs/{id}/saved", null)).StatusCode);
        var application = new { status = "Interviewing", notes = "Call on Monday" };
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync($"/api/jobs/{id}/application", application)).StatusCode);

        var tracked = Assert.Single((await client.GetAsync<JobPageDto>("/api/jobs?tracking=Applied")).Jobs.Items);
        Assert.Equal((true, ApplicationStatus.Interviewing, "Call on Monday"), (tracked.IsSaved, tracked.ApplicationStatus, tracked.ApplicationNotes));
        Assert.Empty((await other.GetAsync<JobPageDto>("/api/jobs?tracking=Applied")).Jobs.Items);
        var dashboard = await client.GetAsync<UserDashboardDto>("/api/me/dashboard");
        Assert.Equal((1, 1, 1), (dashboard.SavedJobs, dashboard.AppliedJobs, dashboard.ResumeCount));
        Assert.NotEmpty(dashboard.BestMatches);

        await client.DeleteAsync($"/api/jobs/{id}/saved");
        await client.DeleteAsync($"/api/jobs/{id}/application");
        Assert.Empty((await client.GetAsync<JobPageDto>("/api/jobs?tracking=Saved")).Jobs.Items);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsync("/api/jobs/999999/saved", null)).StatusCode);
    }

    [Fact]
    public async Task Companies_are_ranked_within_their_categories()
    {
        var client = await factory.SignUpWithResumeAsync();
        var groups = (await client.GetAsync<CompanyRecommendationsDto>("/api/me/companies")).Groups;

        var okta = groups.First(g => g.Companies.Any(c => c.Name == "Okta")).Companies.Single(c => c.Name == "Okta");
        Assert.Equal((".NET Developer", 2), (okta.BestJobTitle, okta.OpenJobs));
    }

    [Fact]
    public async Task Companies_can_be_limited_to_a_location()
    {
        var client = await factory.SignUpWithResumeAsync();

        Assert.Equal((1, ".NET Developer"), await OktaIn("Pune"));
        Assert.Null(await OktaIn("Kochi"));

        async Task<(int, string)?> OktaIn(string location) =>
            (await client.GetAsync<CompanyRecommendationsDto>($"/api/me/companies?location={location}")).Groups
                .SelectMany(g => g.Companies).Where(c => c.Name == "Okta")
                .Select(c => ((int, string)?)(c.OpenJobs, c.BestJobTitle)).FirstOrDefault();
    }

    [Fact]
    public async Task A_refresh_updates_closes_and_survives_failures()
    {
        var (client, _) = await factory.SignUpAsync();
        factory.Board.Boards["stripe"] = [FakeJobBoard.Job("s1", "Python Developer", "Python and Django"), FakeJobBoard.Job("s2", "Data Engineer", "Spark")];
        factory.Board.Boards["mongodb"] = [FakeJobBoard.Job("m1", "Cloud Engineer", "AWS")];
        await factory.SyncAsync();
        var closing = await FindAsync(client, "s2");
        await client.PutAsync($"/api/jobs/{closing.Id}/saved", null);

        factory.Board.Boards["stripe"] = [FakeJobBoard.Job("s1", "Senior Python Developer", "Python and Flask")];
        factory.Board.Boards["mongodb"] = null;
        var result = await factory.SyncAsync();

        Assert.Equal(1, result.FailedCompanies);
        var updated = await FindAsync(client, "s1");
        Assert.Equal("Senior Python Developer", updated.Title);
        Assert.Equal(["Flask", "Python"], updated.Skills);
        Assert.DoesNotContain(await ListAsync(client), j => j.Id == closing.Id);
        Assert.False(Assert.Single((await client.GetAsync<JobPageDto>("/api/jobs?tracking=Saved")).Jobs.Items).IsActive);
        Assert.NotNull(await FindAsync(client, "m1")); // The failed company keeps its jobs.
    }

    [Fact]
    public async Task Jobs_of_a_job_site_are_stored_per_company_without_repeating_companies_with_their_own_feed()
    {
        var client = await factory.SignUpWithResumeAsync();
        static AggregatedJob Job(string company, string id) =>
            new(company, "https://himalayas.app/companies/x", FakeJobBoard.Job(id, "C# Developer", "C# and SQL Server"));
        factory.Aggregator.Jobs = [Job("Newco Labs", "h1"), Job("NEWCO labs ", "h2"), Job("Otherco", "h3"), Job("okta", "h4")];
        await factory.SyncAsync();

        var job = (await FindAsync(client, "h1"))!;
        Assert.Equal(("Newco Labs", "Himalayas"), (job.CompanyName, job.SourceName));
        Assert.True(job.CompanyId > 100_000); // Leaves room for companies that later versions add.
        Assert.Equal(job.CompanyId, (await FindAsync(client, "h2"))!.CompanyId);
        Assert.DoesNotContain(await ListAsync(client), j => j.ApplyUrl.EndsWith("/h4"));
        var groups = (await client.GetAsync<CompanyRecommendationsDto>("/api/me/companies")).Groups;
        Assert.Contains(groups.Single(g => g.Category == "More companies").Companies, c => c.Name == "Newco Labs");

        factory.Aggregator.Jobs = null; // Unreachable: everything stays.
        Assert.True((await factory.SyncAsync()).FailedCompanies > 0);
        Assert.Contains(await ListAsync(client), j => j.ApplyUrl.EndsWith("/h3"));

        factory.Aggregator.Jobs = [Job("Newco Labs", "h1")];
        await factory.SyncAsync();
        var left = (await ListAsync(client)).Where(j => j.SourceName == "Himalayas");
        Assert.Equal(["https://example.com/h1"], left.Select(j => j.ApplyUrl));

        // A second site adds only what the first does not have, and is not asked again before its interval is over.
        factory.Aggregator.SourceName = "Jooble";
        factory.Aggregator.MinInterval = TimeSpan.FromHours(23);
        factory.Aggregator.Jobs = [Job("\u200Bnewco labs", "j1"), Job("Thirdco", "j2") with { CompanyUrl = null }, Job("Third\u200Bco", "j2")];
        await factory.SyncAsync();
        factory.Aggregator.Jobs = [];
        await factory.SyncAsync();
        Assert.Equal(["https://example.com/j2"], (await ListAsync(client)).Where(j => j.SourceName == "Jooble").Select(j => j.ApplyUrl));
        Assert.NotNull(await FindAsync(client, "h1"));

        factory.Aggregator.MinInterval = TimeSpan.Zero;
        await factory.SyncAsync();
        factory.Aggregator.SourceName = "Himalayas";

        factory.Aggregator.Jobs = [];
        await factory.SyncAsync();
    }

    [Fact]
    public async Task Admins_can_add_and_hide_jobs_and_manage_companies()
    {
        var (admin, _) = await factory.SignInAsAdminAsync();
        var (user, _) = await factory.SignUpAsync();
        var name = $"Acme {Guid.NewGuid():N}";
        var company = new SaveCompanyRequest(name, "https://acme.test", true, null, null, [3, 5]);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PostAsJsonAsync("/api/admin/companies", company)).StatusCode);
        Assert.False((await admin.PostAsJsonAsync("/api/admin/companies", company)).IsSuccessStatusCode); // The name is taken.
        var saved = Assert.Single((await admin.GetAsync<PagedResult<AdminCompanyDto>>($"/api/admin/companies?search={name}")).Items);

        var job = new CreateJobRequest(saved.Id, "React Developer", "Build pages with React and TypeScript. Freshers with 0-1 years may apply.", "Bangalore", "https://acme.test/job");
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PostAsJsonAsync("/api/admin/jobs", job)).StatusCode);
        Assert.False((await admin.PostAsJsonAsync("/api/admin/jobs", job with { ApplyUrl = "javascript:alert(1)" })).IsSuccessStatusCode);
        var listed = Assert.Single((await user.GetAsync<JobPageDto>($"/api/jobs?companyId={saved.Id}")).Jobs.Items);
        Assert.Equal(("Bengaluru", 0m), (listed.Location, listed.MinExperienceYears));

        await admin.PatchAsJsonAsync($"/api/admin/jobs/{listed.Id}", new { isHidden = true });
        Assert.Empty((await user.GetAsync<JobPageDto>($"/api/jobs?companyId={saved.Id}")).Jobs.Items);
        Assert.True((await admin.GetAsync<AdminReportsDto>("/api/admin/reports")).JobsBySource.Count > 0);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsync("/api/admin/job-sources/sync", null)).StatusCode);
    }

    [Fact]
    public async Task Admins_can_open_an_uploaded_resume()
    {
        await factory.SignUpWithResumeAsync();
        var (admin, _) = await factory.SignInAsAdminAsync();
        var resume = (await admin.GetAsync<PagedResult<AdminResumeDto>>("/api/admin/resumes")).Items[0];
        Assert.StartsWith("%PDF", await admin.GetStringAsync($"/api/admin/resumes/{resume.Id}/file"));
    }

    private static async Task<IReadOnlyList<JobDto>> ListAsync(HttpClient client) =>
        [.. (await client.GetAsync<JobPageDto>("/api/jobs?pageSize=50")).Jobs.Items];

    private static async Task<JobDto> FindAsync(HttpClient client, string externalId) =>
        (await ListAsync(client)).Single(j => j.ApplyUrl == $"https://example.com/{externalId}");
}
