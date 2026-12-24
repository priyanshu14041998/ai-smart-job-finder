using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Resumes;
using JobFinder.Domain.Enums;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;
using PageSize = UglyToad.PdfPig.Content.PageSize;

namespace JobFinder.Tests;

public static class TestResumes
{
    public static readonly string[] Lines =
    [
        "Asha Verma",
        "asha.verma@example.com, Pune",
        "Skills: C#, ASP.NET Core, JavaScript, SQL Server",
        "Software Engineer at Contoso Ltd, Jan 2022 - Dec 2024",
        "Built REST APIs for an order management system used by 40 stores.",
        "B.Tech Computer Science, Pune University, 2021",
    ];

    public static byte[] Pdf(params string[] lines)
    {
        var builder = new PdfDocumentBuilder();
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        var page = builder.AddPage(PageSize.A4);
        for (var i = 0; i < lines.Length; i++) page.AddText(lines[i], 11, new PdfPoint(50, 780 - i * 20), font);
        return builder.Build();
    }

    public static byte[] Docx(string header, params string[] lines)
    {
        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var main = document.AddMainDocumentPart();
            main.Document = new Document(new Body(lines.Select(Line)));
            main.AddNewPart<HeaderPart>().Header = new Header(Line(header));
        }
        return stream.ToArray();

        static Paragraph Line(string text) => new(new Run(new Text(text)));
    }

    public static byte[] Text(string text) => Encoding.UTF8.GetBytes(text);
}

public class FakeResumeAnalyzer : IResumeAnalyzer
{
    public bool IsConfigured => true;

    public static ResumeAnalysisResult Result { get; } = new(
        new ResumeFacts("Asha Verma", "asha.verma@example.com", "+91 99999 99999", "Pune",
            [new("C#", SkillCategory.Language), new("ASP.NET Core", SkillCategory.Framework), new("Kubernetes", SkillCategory.Cloud)],
            [new("Contoso Ltd", "Software Engineer", "Jan 2022 - Dec 2024"), new("Google", "Architect", null)],
            [new("B.Tech Computer Science", "Pune University", "2021")], [], ["AWS Solutions Architect"], []),
        TotalExperienceYears: 3, OverallScore: 64, AtsScore: 140,
        "Summary", "Skills", "Experience", ["Clear"], ["Few numbers"], ["Docker"], ["Add a phone number"], ["Backend Developer"], ["Contoso"])
    { Model = "fake" };

    public Task<ResumeAnalysisResult> AnalyzeAsync(string resumeText, CancellationToken ct = default) =>
        Task.FromResult(Result);
}
