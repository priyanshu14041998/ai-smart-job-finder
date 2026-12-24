using System.Net;
using System.Net.Http.Json;
using System.Text;
using JobFinder.Application.Assistant;
using JobFinder.Application.Tailoring;
using JobFinder.Domain.Enums;

namespace JobFinder.Tests;

public class AiFeatureTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly CreateTailoredResumeRequest Target = new(
        null, "Backend Developer", "Fabrikam", "We need C#, SQL Server, Docker and Kubernetes. " + new string('x', 100));

    [Fact]
    public async Task Invented_facts_are_removed_and_reported()
    {
        var client = await factory.SignUpWithResumeAsync();

        var resume = await CreateAsync(client);

        var content = resume.Document.Content;
        Assert.Equal(["C#"], content.Skills);
        Assert.Equal(["asha.verma@example.com"], content.Contact);
        Assert.Null(content.Summary); // Claims 12 years.
        Assert.Empty(content.Certifications);
        var job = Assert.Single(content.Experience);
        Assert.Equal("Contoso Ltd", job.Subtitle);
        Assert.Equal(["Built REST APIs for an order management system used by 40 stores."], job.Bullets);
        Assert.Contains("Architect, Google", resume.Document.Removed);
        Assert.Contains("C#", resume.MatchingSkills);
        Assert.Equal(["Docker", "Kubernetes"], resume.MissingSkills);
    }

    [Fact]
    public async Task The_pdf_needs_confirmation_and_new_answers_need_it_again()
    {
        var client = await factory.SignUpWithResumeAsync();
        var url = $"/api/tailored-resumes/{(await CreateAsync(client)).Id}";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync($"{url}/pdf")).StatusCode);

        await (await client.PostAsync($"{url}/confirm", null)).ReadAsync<TailoredResumeDto>();
        Assert.Equal("%PDF", Encoding.ASCII.GetString(await client.GetByteArrayAsync($"{url}/pdf"), 0, 4));

        var answered = await (await AnswerAsync(FakeResumeTailor.Question, "Yes, I used Docker at Contoso.")).ReadAsync<TailoredResumeDto>();
        Assert.Equal(CustomizedResumeStatus.AwaitingConfirmation, answered.Status);
        Assert.Contains("Docker", answered.Document.Content.Skills); // Now stated by the candidate.
        Assert.DoesNotContain("Kubernetes", answered.Document.Content.Skills);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync($"{url}/pdf")).StatusCode);

        Assert.Equal(HttpStatusCode.BadRequest, (await AnswerAsync("A question nobody asked", "I know Kubernetes")).StatusCode);

        Task<HttpResponseMessage> AnswerAsync(string question, string answer) =>
            client.PostAsJsonAsync($"{url}/answers", new AnswerQuestionsRequest([new(question, answer)]));
    }

    [Fact]
    public async Task Tailoring_needs_a_resume_and_a_real_description()
    {
        var (empty, _) = await factory.SignUpAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await empty.PostAsJsonAsync("/api/tailored-resumes", Target)).StatusCode);
        var client = await factory.SignUpWithResumeAsync();
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync("/api/tailored-resumes", Target with { JobDescription = "short" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.PostAsJsonAsync("/api/tailored-resumes", new CreateTailoredResumeRequest(999_999, null, null, null))).StatusCode);
    }

    [Fact]
    public async Task Other_users_cannot_reach_tailored_resumes_or_conversations()
    {
        var owner = await factory.SignUpWithResumeAsync();
        var (other, _) = await factory.SignUpAsync();
        var url = $"/api/tailored-resumes/{(await CreateAsync(owner)).Id}";
        var chat = await SendAsync(owner, new ChatRequest(null, null, "Hello"));

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"{url}/confirm", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/assistant/conversations/{chat.ConversationId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await other.PostAsJsonAsync("/api/assistant/conversations", new ChatRequest(chat.ConversationId, null, "Hi"))).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await owner.DeleteAsync(url)).StatusCode);
        Assert.Empty(await owner.GetAsync<List<TailoredResumeSummaryDto>>("/api/tailored-resumes"));
    }

    [Fact]
    public async Task A_conversation_continues_with_its_history_and_the_resume()
    {
        var client = await factory.SignUpWithResumeAsync();
        var first = await SendAsync(client, new ChatRequest(null, null, "First"));
        var second = await SendAsync(client, new ChatRequest(first.ConversationId, null, "Second"));

        Assert.Equal(4, second.Messages.Count);
        Assert.StartsWith("Reply to 3: Second", second.Messages[^1].Content);
        Assert.Contains("Contoso Ltd", second.Messages[^1].Content);
        var summary = Assert.Single(await client.GetAsync<List<ConversationSummaryDto>>("/api/assistant/conversations"));
        Assert.Equal("First", summary.FirstMessage);
        Assert.Equal(4, (await client.GetAsync<ConversationDto>($"/api/assistant/conversations/{first.ConversationId}")).Messages.Count);
    }

    private static async Task<TailoredResumeDto> CreateAsync(HttpClient client) =>
        await (await client.PostAsJsonAsync("/api/tailored-resumes", Target)).ReadAsync<TailoredResumeDto>();

    private static async Task<ConversationDto> SendAsync(HttpClient client, ChatRequest request) =>
        await (await client.PostAsJsonAsync("/api/assistant/conversations", request)).ReadAsync<ConversationDto>();
}
