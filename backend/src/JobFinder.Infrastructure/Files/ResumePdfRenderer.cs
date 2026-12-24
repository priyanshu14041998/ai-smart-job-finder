using JobFinder.Application.Interfaces;
using JobFinder.Application.Tailoring;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace JobFinder.Infrastructure.Files;

/// <summary>One column, real text and standard headings, because applicant tracking systems read those most reliably.</summary>
public class ResumePdfRenderer : IResumePdfRenderer
{
    private const string Accent = "#115E59";

    // Free for individuals and companies below the revenue limit in https://www.questpdf.com/license/
    static ResumePdfRenderer() => QuestPDF.Settings.License = LicenseType.Community;

    public byte[] Render(ResumeContent content) => Document.Create(document => document.Page(page =>
    {
        page.Size(PageSizes.A4);
        page.Margin(1.8f, Unit.Centimetre);
        page.DefaultTextStyle(style => style.FontSize(10).LineHeight(1.3f));
        page.Content().Column(column =>
        {
            column.Item().Text(content.FullName).FontSize(20).Bold();
            if (!string.IsNullOrWhiteSpace(content.Headline)) column.Item().Text(content.Headline).FontSize(12).FontColor(Accent);
            if (content.Contact.Count > 0) column.Item().PaddingTop(2).Text(string.Join("  |  ", content.Contact));

            if (!string.IsNullOrWhiteSpace(content.Summary))
            {
                Heading(column, "Summary");
                column.Item().Text(content.Summary);
            }
            if (content.Skills.Count > 0)
            {
                Heading(column, "Skills");
                column.Item().Text(string.Join(", ", content.Skills));
            }
            Entries(column, "Experience", content.Experience);
            Entries(column, "Projects", content.Projects);
            Entries(column, "Education", content.Education);
            if (content.Certifications.Count > 0)
            {
                Heading(column, "Certifications");
                foreach (var certification in content.Certifications) Bullet(column, certification);
            }
        });
    })).GeneratePdf();

    private static void Entries(ColumnDescriptor column, string heading, List<ResumeEntry> entries)
    {
        if (entries.Count == 0) return;
        Heading(column, heading);
        foreach (var entry in entries)
        {
            column.Item().PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span(entry.Title).Bold();
                    if (!string.IsNullOrWhiteSpace(entry.Subtitle)) text.Span($", {entry.Subtitle}");
                });
                if (!string.IsNullOrWhiteSpace(entry.Period)) row.AutoItem().PaddingLeft(10).Text(entry.Period);
            });
            foreach (var bullet in entry.Bullets) Bullet(column, bullet);
        }
    }

    private static void Heading(ColumnDescriptor column, string text) =>
        column.Item().EnsureSpace(50).PaddingTop(10).PaddingBottom(4).BorderBottom(0.75f).BorderColor(Accent)
            .Text(text).FontSize(12).Bold().FontColor(Accent);

    private static void Bullet(ColumnDescriptor column, string text) => column.Item().PaddingTop(1).Row(row =>
    {
        row.ConstantItem(12).Text("•");
        row.RelativeItem().Text(text);
    });
}
