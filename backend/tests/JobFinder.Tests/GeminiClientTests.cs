using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using JobFinder.Application.Common;
using JobFinder.Application.Resumes;
using JobFinder.Infrastructure.Ai;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace JobFinder.Tests;

/// <summary>Uses canned responses in the format documented by Google; nothing is sent over the network.</summary>
public class GeminiClientTests
{
    [Fact]
    public async Task A_completed_answer_is_parsed_and_the_request_is_not_stored()
    {
        var json = JsonSerializer.Serialize(FakeResumeAnalyzer.Result, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
        });
        var server = new StubServer((HttpStatusCode.OK, Answer("completed", json)));

        var result = await Analyzer(server).AnalyzeAsync("resume text");

        Assert.Equal("Asha Verma", result.Facts.FullName);
        Assert.Equal(("test-model", 7, 72), (result.Model, result.InputTokens, result.OutputTokens));
        Assert.Equal("https://generativelanguage.googleapis.com/v1beta/interactions", server.Url);
        Assert.False(server.Body!["store"]!.GetValue<bool>());
        Assert.Contains("resume text", server.Body["input"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("incomplete", "{}")]
    [InlineData("completed", "{\"overallScore\":")]
    [InlineData("completed", "{\"overallScore\":50}")]
    public async Task Unusable_answers_are_reported_as_unavailable(string status, string text)
    {
        var server = new StubServer((HttpStatusCode.OK, Answer(status, text)));
        await Assert.ThrowsAsync<ServiceUnavailableException>(() => Analyzer(server).AnalyzeAsync("x"));
    }

    [Fact]
    public async Task A_bad_key_is_not_retried()
    {
        var server = new StubServer((HttpStatusCode.BadRequest, """[{"error":{"message":"API key not valid."}}]"""));
        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => Analyzer(server).AnalyzeAsync("x"));
        Assert.Contains("API key", error.Message);
        Assert.Equal(1, server.Calls);
    }

    [Fact]
    public async Task A_temporary_failure_is_retried()
    {
        var server = new StubServer((HttpStatusCode.ServiceUnavailable, "{}"), (HttpStatusCode.OK, Answer("incomplete", "")));
        await Assert.ThrowsAsync<ServiceUnavailableException>(() => Analyzer(server).AnalyzeAsync("x"));
        Assert.Equal(2, server.Calls);
    }

    [Fact]
    public async Task Without_a_key_nothing_is_sent()
    {
        var server = new StubServer();
        await Assert.ThrowsAsync<ServiceUnavailableException>(() => Analyzer(server, key: "").AnalyzeAsync("x"));
        Assert.Equal(0, server.Calls);
    }

    private static GeminiResumeAnalyzer Analyzer(StubServer server, string key = "test-key") => new(
        new GeminiClient(
            new HttpClient(server) { BaseAddress = new Uri("https://generativelanguage.googleapis.com/") },
            Options.Create(new GeminiOptions { ApiKey = key, Model = "test-model" }),
            NullLogger<GeminiClient>.Instance),
        TimeProvider.System);

    private static string Answer(string status, string text) => new JsonObject
    {
        ["status"] = status,
        ["steps"] = new JsonArray(
            new JsonObject { ["type"] = "thought", ["signature"] = "abc" },
            new JsonObject
            {
                ["type"] = "model_output",
                ["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = text }),
            }),
        ["usage"] = new JsonObject
        {
            ["total_input_tokens"] = 7, ["total_output_tokens"] = 23, ["total_thought_tokens"] = 49,
        },
    }.ToJsonString();

    private class StubServer(params (HttpStatusCode Status, string Body)[] responses) : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public string? Url { get; private set; }
        public JsonNode? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Url = request.RequestUri!.ToString();
            Body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(ct));
            var (status, body) = responses[Calls++];
            return new HttpResponseMessage(status) { Content = new StringContent(body) };
        }
    }
}
