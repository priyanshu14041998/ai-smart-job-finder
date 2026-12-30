using System.Net;
using System.Net.Http.Json;
using JobFinder.Application.Admin;
using JobFinder.Application.Auth;
using JobFinder.Application.Common;

namespace JobFinder.Tests;

public class AdminTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/api/admin/dashboard")]
    [InlineData("/api/admin/users")]
    [InlineData("/api/admin/companies")]
    [InlineData("/api/admin/categories")]
    [InlineData("/api/admin/job-sources")]
    [InlineData("/api/admin/jobs")]
    [InlineData("/api/admin/resumes")]
    [InlineData("/api/admin/resumes/1/file")]
    [InlineData("/api/admin/reports")]
    public async Task Admin_endpoints_are_closed_to_everyone_else(string url)
    {
        var (user, _) = await factory.SignUpAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task A_user_cannot_change_account_status()
    {
        var (user, session) = await factory.SignUpAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await SetStatus(user, session.User.Id, false)).StatusCode);
    }

    [Fact]
    public async Task Dashboard_reads_the_stored_procedure()
    {
        var (admin, _) = await factory.SignInAsAdminAsync();
        await factory.SignUpAsync();

        var summary = await admin.GetFromJsonAsync<DashboardSummaryDto>("/api/admin/dashboard");

        Assert.True(summary!.TotalUsers >= 2);
        Assert.True(summary.NewUsersLast7Days >= 2);
        Assert.Equal(12, summary.EnabledJobSources);
        Assert.Equal(0, summary.TotalResumes);
    }

    [Fact]
    public async Task User_search_filters_and_pages()
    {
        var marker = $"Zed{Guid.NewGuid():N}";
        for (var i = 0; i < 3; i++) await factory.SignUpAsync(ApiFactory.NewUser($"{marker} {i}"));
        var (admin, _) = await factory.SignInAsAdminAsync();

        var page = await admin.GetFromJsonAsync<PagedResult<UserListItemDto>>(
            $"/api/admin/users?search={marker}&page=2&pageSize=2");

        Assert.Equal(3, page!.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal($"{marker} 0", Assert.Single(page.Items).FullName); // Newest first.
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync("/api/admin/users?pageSize=1000")).StatusCode);
    }

    [Fact]
    public async Task Deactivation_locks_the_user_out_at_once_and_can_be_undone()
    {
        var request = ApiFactory.NewUser();
        var (user, session) = await factory.SignUpAsync(request);
        var (admin, _) = await factory.SignInAsAdminAsync();
        var login = new LoginRequest(request.Email, request.Password);

        Assert.Equal(HttpStatusCode.NoContent, (await SetStatus(admin, session.User.Id, false)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await user.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await user.PostAsync("/api/auth/refresh", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/auth/login", login)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await SetStatus(admin, session.User.Id, true)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await user.PostAsJsonAsync("/api/auth/login", login)).StatusCode);
    }

    [Fact]
    public async Task Status_change_validates_its_target_and_body()
    {
        var (admin, session) = await factory.SignInAsAdminAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await SetStatus(admin, session.User.Id, false)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await SetStatus(admin, 999_999, false)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await admin.PatchAsJsonAsync($"/api/admin/users/{session.User.Id}/status", new { })).StatusCode);
    }

    private static Task<HttpResponseMessage> SetStatus(HttpClient client, int id, bool isActive) =>
        client.PatchAsJsonAsync($"/api/admin/users/{id}/status", new SetUserStatusRequest(isActive));
}
