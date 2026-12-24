using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using JobFinder.Application.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobFinder.Infrastructure.Ai;

public class GeminiOptions
{
    public const string SectionName = "Gemini";

    /// <summary>Optional: without a key the application runs, but AI features report that they are not set up.</summary>
    public string? ApiKey { get; init; }

    [Required] public string Model { get; init; } = "";
}

public record AiResponse<T>(T Value, string Model, int InputTokens, int OutputTokens);

/// <summary>Minimal client for the Gemini Interactions API (https://ai.google.dev/api/interactions-api).</summary>
public class GeminiClient(HttpClient http, IOptions<GeminiOptions> options, ILogger<GeminiClient> logger)
{
    private const int MaxAttempts = 3;
    private const string Incomplete = "The AI could not produce a complete result. Please try again.";
    private const string TryLater = "The AI service is not responding right now. Please try again in a minute.";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private readonly GeminiOptions _options = options.Value;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    /// <summary>Asks for an answer in the shape of <paramref name="schema"/> and deserializes it.</summary>
    public async Task<AiResponse<T>> GenerateAsync<T>(string instruction, string input, JsonNode schema, CancellationToken ct)
    {
        var format = new JsonObject { ["type"] = "text", ["mime_type"] = "application/json", ["schema"] = schema.DeepClone() };
        var response = await AskAsync(instruction, input, format, ct);
        try
        {
            if (JsonSerializer.Deserialize<T>(response.Value, Json) is { } value)
                return new AiResponse<T>(value, response.Model, response.InputTokens, response.OutputTokens);
        }
        catch (JsonException ex)
        {
            // Path only: the message could quote the resume.
            logger.LogError("Gemini returned JSON that does not match the schema at {Path}", ex.Path);
        }
        throw new ServiceUnavailableException(Incomplete);
    }

    /// <summary>Asks for a free-text answer.</summary>
    public async Task<string> GenerateTextAsync(string instruction, string input, CancellationToken ct) =>
        (await AskAsync(instruction, input, format: null, ct)).Value;

    private async Task<AiResponse<string>> AskAsync(string instruction, string input, JsonObject? format, CancellationToken ct)
    {
        if (!IsConfigured)
            throw new ServiceUnavailableException("The AI features are not set up yet. The administrator needs to add a Gemini API key.");

        var body = new JsonObject
        {
            ["model"] = _options.Model,
            ["system_instruction"] = instruction,
            ["input"] = input,
            ["store"] = false, // Resumes are personal data; do not keep the conversation at Google.
        };
        if (format is not null) body["response_format"] = format;

        var interaction = await SendAsync(body, ct);
        var text = string.Concat((interaction.Steps ?? [])
            .Where(s => s.Type == "model_output")
            .SelectMany(s => s.Content ?? [])
            .Where(c => c.Type == "text")
            .Select(c => c.Text));

        if (interaction.Status != "completed" || string.IsNullOrWhiteSpace(text))
        {
            logger.LogError("Gemini interaction ended with status {Status} and {Length} characters", interaction.Status, text.Length);
            throw new ServiceUnavailableException(Incomplete);
        }
        return new AiResponse<string>(text, _options.Model,
            interaction.Usage?.TotalInputTokens ?? 0,
            (interaction.Usage?.TotalOutputTokens ?? 0) + (interaction.Usage?.TotalThoughtTokens ?? 0));
    }

    private async Task<Interaction> SendAsync(JsonObject body, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "v1beta/interactions")
                {
                    Content = JsonContent.Create(body),
                };
                request.Headers.Add("x-goog-api-key", _options.ApiKey);

                using var response = await http.SendAsync(request, ct);
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<Interaction>(ct)
                        ?? throw new JsonException("Empty response.");

                var error = await response.Content.ReadAsStringAsync(ct);
                logger.LogError("Gemini request failed with {Status}: {Error}",
                    (int)response.StatusCode, error[..Math.Min(500, error.Length)]);

                var isTransient = response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.RequestTimeout
                    || (int)response.StatusCode >= 500;
                if (!isTransient)
                    throw new ServiceUnavailableException(
                        "The AI service rejected the request. The administrator should check the Gemini API key and model.");
                if (attempt == MaxAttempts)
                    throw new ServiceUnavailableException(response.StatusCode == HttpStatusCode.TooManyRequests
                        ? "The AI usage limit has been reached. Please try again later."
                        : TryLater);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Could not reach Gemini");
                if (attempt == MaxAttempts) throw new ServiceUnavailableException(TryLater);
            }
            catch (JsonException)
            {
                logger.LogError("Gemini returned an unreadable response");
                throw new ServiceUnavailableException(TryLater);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                // The timeout is already long, so do not wait for it again.
                logger.LogError("Gemini timed out");
                throw new ServiceUnavailableException("The AI service took too long to answer. Please try again.");
            }

            await Task.Delay(TimeSpan.FromSeconds(attempt * 2 + Random.Shared.NextDouble()), ct);
        }
    }

    private record Interaction(string? Status, List<Step>? Steps, Usage? Usage);
    private record Step(string? Type, List<ContentPart>? Content);
    private record ContentPart(string? Type, string? Text);
    private record Usage(
        [property: JsonPropertyName("total_input_tokens")] int? TotalInputTokens,
        [property: JsonPropertyName("total_output_tokens")] int? TotalOutputTokens,
        [property: JsonPropertyName("total_thought_tokens")] int? TotalThoughtTokens);
}
