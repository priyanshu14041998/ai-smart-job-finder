using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Jobs;
using JobFinder.Application.Resumes;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Tests;

public static class ApiFactoryExtensions
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static async Task<T> GetAsync<T>(this HttpClient client, string url) => (await client.GetFromJsonAsync<T>(url, Json))!;

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public static async Task<HttpClient> SignUpWithResumeAsync(this ApiFactory factory)
    {
        var (client, _) = await factory.SignUpAsync();
        var file = new MultipartFormDataContent { { new ByteArrayContent(TestResumes.Pdf(TestResumes.Lines)), "file", "cv.pdf" } };
        await (await client.PostAsync("/api/resumes", file)).ReadAsync<ResumeDetailDto>();
        return client;
    }

    public static async Task<JobSyncResult> SyncAsync(this ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IJobSyncService>().SyncAsync();
    }
}
