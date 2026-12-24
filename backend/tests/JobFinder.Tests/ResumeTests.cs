using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Enums;

namespace JobFinder.Tests;

public class ResumeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [Fact]
    public async Task Pdf_upload_extracts_the_text_and_keeps_the_original()
    {
        var (client, _) = await factory.SignUpAsync();
        var pdf = TestResumes.Pdf(TestResumes.Lines);

        var resume = await Read(await Upload(client, "My CV.pdf", pdf), HttpStatusCode.Created);

        Assert.Equal("My CV.pdf", resume.FileName);
        Assert.Equal(ResumeStatus.TextExtracted, resume.Status);
        Assert.Contains("ASP.NET Core", resume.ExtractedText);
        Assert.Contains("asha.verma@example.com", resume.ExtractedText);
        Assert.Equal(pdf, await client.GetByteArrayAsync($"/api/resumes/{resume.Id}/file"));
    }

    [Fact]
    public async Task Docx_upload_includes_text_from_the_page_header()
    {
        var (client, _) = await factory.SignUpAsync();
        var docx = TestResumes.Docx("Phone 98765 43210", TestResumes.Lines);

        var resume = await Read(await Upload(client, "cv.docx", docx), HttpStatusCode.Created);

        Assert.Contains("98765 43210", resume.ExtractedText);
        Assert.Contains("Contoso Ltd", resume.ExtractedText);
    }

    // Files are built inside the test: xUnit serializes parameters, which takes minutes for a 5 MB array.
    [Theory]
    [InlineData("cv.txt", "text", "PDF or DOCX")]
    [InlineData("cv.doc", "text", ".doc format")]
    [InlineData("cv.pdf", "text", "does not match")]
    [InlineData("cv.docx", "pdf", "does not match")]
    [InlineData("cv.pdf", "broken pdf", "could not be read")]
    [InlineData("cv.docx", "broken docx", "could not be read")]
    [InlineData("scan.pdf", "pdf without text", "Almost no text")]
    [InlineData("big.pdf", "oversized", "larger than 5 MB")]
    public async Task Unusable_files_are_rejected_with_a_reason(string name, string kind, string reason)
    {
        byte[] content = kind switch
        {
            "text" => TestResumes.Text("plain text"),
            "pdf" => TestResumes.Pdf(TestResumes.Lines),
            "broken pdf" => TestResumes.Text("%PDF-1.7 and then garbage"),
            "broken docx" => [.. "PK\u0003\u0004"u8, .. new byte[200]],
            "pdf without text" => TestResumes.Pdf(),
            "oversized" => [.. "%PDF-"u8, .. new byte[ResumeService.MaxFileSizeBytes]],
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        var (client, _) = await factory.SignUpAsync();
        var response = await Upload(client, name, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(reason, await response.Content.ReadAsStringAsync());
        Assert.Empty((await client.GetFromJsonAsync<ResumeListDto>("/api/resumes", Json))!.Resumes);
    }

    [Fact]
    public async Task Analysis_is_stored_without_facts_the_resume_does_not_state()
    {
        var (client, _) = await factory.SignUpAsync();
        var id = (await Read(await Upload(client, "cv.pdf", TestResumes.Pdf(TestResumes.Lines)), HttpStatusCode.Created)).Id;

        await Read(await client.PostAsync($"/api/resumes/{id}/analyze", null), HttpStatusCode.OK);
        var resume = (await client.GetFromJsonAsync<ResumeDetailDto>($"/api/resumes/{id}", Json))!;

        Assert.Equal(ResumeStatus.Analyzed, resume.Status);
        Assert.Equal(64, resume.Analysis!.OverallScore);
        Assert.Equal(100, resume.Analysis.AtsScore); // The fake answers 140.
        var facts = resume.Analysis.Facts!;
        Assert.Equal(["C#", "ASP.NET Core"], facts.Skills.Select(s => s.Name));
        Assert.Equal("Contoso Ltd", Assert.Single(facts.Experience).Company);
        Assert.Equal("asha.verma@example.com", facts.Email);
        Assert.Null(facts.Phone);
        Assert.Empty(facts.Certifications);
        Assert.Equal(64, Assert.Single((await client.GetFromJsonAsync<ResumeListDto>("/api/resumes", Json))!.Resumes).OverallScore);
    }

    [Fact]
    public async Task Analysis_requests_are_limited_per_user()
    {
        var (client, _) = await factory.SignUpAsync();
        var id = (await Read(await Upload(client, "cv.pdf", TestResumes.Pdf(TestResumes.Lines)), HttpStatusCode.Created)).Id;

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 8; i++) statuses.Add((await client.PostAsync($"/api/resumes/{id}/analyze", null)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, statuses[0]);
        Assert.Contains(HttpStatusCode.TooManyRequests, statuses);
    }

    [Fact]
    public async Task Another_users_resume_does_not_exist_for_me()
    {
        var (owner, _) = await factory.SignUpAsync();
        var (other, _) = await factory.SignUpAsync();
        var (admin, _) = await factory.SignInAsAdminAsync();
        var url = $"/api/resumes/{(await Read(await Upload(owner, "cv.pdf", TestResumes.Pdf(TestResumes.Lines)), HttpStatusCode.Created)).Id}";

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"{url}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"{url}/analyze", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_record_and_the_file()
    {
        var (client, _) = await factory.SignUpAsync();
        var before = StoredFiles();
        var id = (await Read(await Upload(client, "cv.pdf", TestResumes.Pdf(TestResumes.Lines)), HttpStatusCode.Created)).Id;
        await client.PostAsync($"/api/resumes/{id}/analyze", null);
        Assert.Equal(before + 1, StoredFiles());

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/resumes/{id}")).StatusCode);

        Assert.Equal(before, StoredFiles());
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/resumes/{id}")).StatusCode);

        int StoredFiles() => Directory.Exists(factory.StoragePath) ? Directory.GetFiles(factory.StoragePath).Length : 0;
    }

    private static Task<HttpResponseMessage> Upload(HttpClient client, string name, byte[] content) =>
        client.PostAsync("/api/resumes", new MultipartFormDataContent { { new ByteArrayContent(content), "file", name } });

    private static async Task<ResumeDetailDto> Read(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ResumeDetailDto>(Json))!;
    }
}

public class FactCheckerTests
{
    [Theory]
    [InlineData("I know JavaScript", "Java", false)]
    [InlineData("I know C# well", "C", false)]
    [InlineData("I know C and SQL.", "C", true)]
    [InlineData("I know C# well", "C#", true)]
    [InlineData("I know ASP .NET\nCore", "ASP.NET Core", true)]
    [InlineData("I know Docker", "Kubernetes", false)]
    [InlineData("मुझे प्रबंधन आता है", "प्रबंधन", true)]
    public void Only_stated_skills_are_kept(string text, string skill, bool isKept)
    {
        var facts = new ResumeFacts(null, null, null, null, [new(skill, SkillCategory.Other)], [], [], [], [], []);
        Assert.Equal(isKept, FactChecker.KeepOnlyStated(facts, text).Skills.Count == 1);
    }
}
