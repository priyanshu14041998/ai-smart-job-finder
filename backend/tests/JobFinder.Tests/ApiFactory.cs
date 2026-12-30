using System.Net.Http.Headers;
using System.Net.Http.Json;
using JobFinder.Application.Auth;
using JobFinder.Application.Assistant;
using JobFinder.Application.Interfaces;
using JobFinder.Infrastructure.Jobs;
using JobFinder.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JobFinder.Tests;

/// <summary>
/// Runs the real API against a throwaway SQL Server database, so migrations, constraints and the stored procedure
/// are tested too. Set JOBFINDER_TEST_SQL to use a server other than localhost.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminEmail = "admin@test.local";
    public const string Password = "correct horse battery";

    private readonly string _connectionString = new SqlConnectionStringBuilder(
        Environment.GetEnvironmentVariable("JOBFINDER_TEST_SQL")
            ?? "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True")
    {
        InitialCatalog = $"JobFinder_Test_{Guid.NewGuid():N}",
    }.ConnectionString;

    public string StoragePath { get; } = Path.Combine(Path.GetTempPath(), $"jobfinder-test-{Guid.NewGuid():N}");

    public FakeJobBoard Board { get; } = new();
    public FakeJobAggregator Aggregator { get; } = new();

    protected virtual int AuthRequestsPerMinute => 10_000;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jwt:Key", "test-only-signing-key-0123456789-abcdef");
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", Password);
        builder.UseSetting("RateLimiting:AuthRequestsPerMinute", AuthRequestsPerMinute.ToString());
        builder.UseSetting("RateLimiting:AiRequestsPerMinute", "3");
        builder.UseSetting("Storage:ResumePath", StoragePath);
        builder.UseSetting("JobSync:Enabled", "false");
        // Tests must never contact the real AI service or career pages.
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IResumeAnalyzer, FakeResumeAnalyzer>();
            services.AddSingleton<IResumeTailor, FakeResumeTailor>();
            services.AddSingleton<ICareerAssistant, FakeCareerAssistant>();
            services.RemoveAll<IJobBoardClient>();
            services.AddSingleton<IJobBoardClient>(Board);
            services.RemoveAll<IJobAggregatorClient>();
            services.AddSingleton<IJobAggregatorClient>(Aggregator);
        });
    }

    public Task InitializeAsync()
    {
        _ = Server; // Starts the host, which creates the database.
        return Task.CompletedTask;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await WithDbAsync(db => db.Database.EnsureDeletedAsync());
        if (Directory.Exists(StoragePath)) Directory.Delete(StoragePath, recursive: true);
        await DisposeAsync();
    }

    public async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public static RegisterRequest NewUser(string name = "Test User") =>
        new(name, $"{Guid.NewGuid():N}@test.local", Password);

    /// <summary>Registers a new user and returns a client that sends their access token and cookie.</summary>
    public async Task<(HttpClient Client, AuthResponse Session)> SignUpAsync(RegisterRequest? request = null) =>
        await AuthenticateAsync("/api/auth/register", request ?? NewUser());

    public async Task<(HttpClient Client, AuthResponse Session)> SignInAsAdminAsync() =>
        await AuthenticateAsync("/api/auth/login", new LoginRequest(AdminEmail, Password));

    private async Task<(HttpClient, AuthResponse)> AuthenticateAsync(string url, object body)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync(url, body);
        response.EnsureSuccessStatusCode();
        var session = (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return (client, session);
    }
}

public class RateLimitedApiFactory : ApiFactory
{
    protected override int AuthRequestsPerMinute => 3;
}
