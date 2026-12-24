using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using JobFinder.Application.Auth;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Register_signs_the_user_in_with_only_the_User_role()
    {
        var (client, session) = await factory.SignUpAsync();

        Assert.Equal(["User"], session.User.Roles);
        var me = await client.GetFromJsonAsync<UserDto>("/api/auth/me");
        Assert.Equal(session.User.Email, me!.Email);
        Assert.Equal(DateTimeKind.Utc, me.CreatedAtUtc.Kind);
    }

    [Fact]
    public async Task Register_rejects_an_email_that_differs_only_in_case()
    {
        var request = ApiFactory.NewUser();
        await factory.SignUpAsync(request);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register", request with { Email = request.Email.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Simultaneous_registrations_with_one_email_create_one_account()
    {
        var request = ApiFactory.NewUser();
        var responses = await Task.WhenAll(Enumerable.Range(0, 6)
            .Select(_ => factory.CreateClient().PostAsJsonAsync("/api/auth/register", request)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(5, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData("", "a@test.local", "long enough password")]
    [InlineData("Name", "not-an-email", "long enough password")]
    [InlineData("Name", "a@test.local", "short")]
    public async Task Register_rejects_invalid_input(string name, string email, string password)
    {
        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register", new RegisterRequest(name, email, password));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_gives_the_same_answer_for_wrong_password_and_unknown_email()
    {
        var request = ApiFactory.NewUser();
        await factory.SignUpAsync(request);
        var client = factory.CreateClient();

        var wrong = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(request.Email, "wrong password"));
        var unknown = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("nobody@test.local", "wrong password"));

        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Contains("Incorrect email or password.", await wrong.Content.ReadAsStringAsync());
        Assert.Contains("Incorrect email or password.", await unknown.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Refresh_works_until_logout()
    {
        var (client, session) = await factory.SignUpAsync();

        var refreshed = await client.PostAsync("/api/auth/refresh", null);
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.Equal(session.User.Id, (await refreshed.Content.ReadFromJsonAsync<AuthResponse>())!.User.Id);

        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync("/api/auth/refresh", null)).StatusCode);
        Assert.True(await factory.WithDbAsync(db =>
            db.RefreshTokens.Where(t => t.UserId == session.User.Id).AllAsync(t => t.RevokedAtUtc != null)));
    }

    [Fact]
    public async Task Refresh_cookie_is_protected_and_the_token_is_not_in_the_body()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser());

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        var token = cookie.Split('=', 2)[1].Split(';')[0];
        Assert.DoesNotContain(token, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Tampered_or_missing_tokens_are_rejected()
    {
        var (client, session) = await factory.SignUpAsync();
        var parts = session.AccessToken.Split('.');
        var forged = $"{parts[0]}.{parts[1]}.{new string('A', parts[2].Length)}";
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", forged);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/auth/me")).StatusCode);
    }
}

public class RateLimitTests(RateLimitedApiFactory factory) : IClassFixture<RateLimitedApiFactory>
{
    [Fact]
    public async Task Repeated_logins_are_throttled()
    {
        var client = factory.CreateClient();
        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 8; i++) // Twice the limit plus slack, in case a new window starts in between.
            statuses.Add((await client.PostAsJsonAsync("/api/auth/login",
                new LoginRequest("nobody@test.local", "wrong password"))).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, statuses[0]);
        Assert.Contains(HttpStatusCode.TooManyRequests, statuses);
    }
}
