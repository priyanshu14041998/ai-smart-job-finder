using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Application.Resumes;
using Microsoft.Extensions.Logging;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace JobFinder.Infrastructure.Files;

public partial class ResumeTextExtractor(ILogger<ResumeTextExtractor> logger) : IResumeTextExtractor
{
    private const int MaxPages = 30;
    private const long MaxCharactersInPart = 20_000_000; // A tiny .docx can unzip to gigabytes.

    public string Extract(byte[] content, ResumeFileType type)
    {
        string text;
        try
        {
            text = type == ResumeFileType.Pdf ? ExtractPdf(content) : ExtractDocx(content);
        }
        catch (Exception ex) when (ex is not AppException)
        {
            // The parsers throw many exception types for damaged files; to the user they all mean the same.
            logger.LogWarning(ex, "Could not read an uploaded {Type} file", type);
            throw new BusinessRuleException("This file could not be read. It may be damaged or password-protected.");
        }
        return Tidy(text);
    }

    private static string ExtractPdf(byte[] content)
    {
        using var pdf = PdfDocument.Open(content);
        if (pdf.NumberOfPages > MaxPages)
            throw new BusinessRuleException($"This document has more than {MaxPages} pages, which is too long for a resume.");
        return string.Join("\n\n", pdf.GetPages().Select(page => ContentOrderTextExtractor.GetText(page)));
    }

    private static string ExtractDocx(byte[] content)
    {
        using var stream = new MemoryStream(content, writable: false);
        using var document = WordprocessingDocument.Open(
            stream, isEditable: false, new OpenSettings { MaxCharactersInPart = MaxCharactersInPart });
        var main = document.MainDocumentPart ?? throw new InvalidDataException("No main document part.");

        // Many CVs keep the name and contact details in the page header.
        var roots = main.HeaderParts.Select(p => (OpenXmlElement?)p.Header)
            .Append(main.Document?.Body)
            .Concat(main.FooterParts.Select(p => (OpenXmlElement?)p.Footer));

        var text = new StringBuilder();
        foreach (var paragraph in roots.OfType<OpenXmlElement>().SelectMany(r => r.Descendants<Paragraph>()))
        {
            // Text boxes are stored twice: a modern version, and a fallback for old Word versions.
            if (paragraph.Ancestors<AlternateContentFallback>().Any()) continue;
            foreach (var node in paragraph.Descendants())
            {
                // A text box holds paragraphs inside a paragraph; those are visited on their own.
                if (node.Ancestors<Paragraph>().First() != paragraph) continue;
                switch (node)
                {
                    case Text t: text.Append(t.Text); break;
                    case TabChar: text.Append('\t'); break;
                    case Break or CarriageReturn: text.Append('\n'); break;
                }
            }
            text.Append('\n');
        }
        return text.ToString();
    }

    private static string Tidy(string text)
    {
        text = text.ReplaceLineEndings("\n");
        text = ControlCharacters().Replace(text, "");
        text = TrailingSpaces().Replace(text, "\n");
        return ManyBlankLines().Replace(text, "\n\n").Trim();
    }

    [GeneratedRegex(@"[\p{Cc}-[\n\t]]")] private static partial Regex ControlCharacters();
    [GeneratedRegex(@"[ \t]+\n")] private static partial Regex TrailingSpaces();
    [GeneratedRegex(@"\n{3,}")] private static partial Regex ManyBlankLines();
}
