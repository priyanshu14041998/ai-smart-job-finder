using System.Text.RegularExpressions;

namespace JobFinder.Application.Resumes;

/// <summary>
/// Removes extracted "facts" that do not occur in the CV. The prompt forbids inventing anything, but a prompt is a
/// request, not a guarantee, so names are checked against the text before they are stored or shown.
/// </summary>
public static class FactChecker
{
    public static ResumeFacts KeepOnlyStated(ResumeFacts facts, string resumeText)
    {
        var text = new StatedText(resumeText);
        bool Stated(string? value) => text.Contains(value);
        string? OrNull(string? value) => Stated(value) ? value : null;

        return new ResumeFacts(
            OrNull(facts.FullName), OrNull(facts.Email), OrNull(facts.Phone), OrNull(facts.Location),
            [.. facts.Skills.Where(s => Stated(s.Name)).DistinctBy(s => s.Name, StringComparer.OrdinalIgnoreCase)],
            [.. facts.Experience.Where(e => Stated(e.Company))
                .Select(e => e with { Title = OrNull(e.Title), Period = OrNull(e.Period) })],
            [.. facts.Education.Where(e => Stated(e.Qualification))
                .Select(e => e with { Institution = OrNull(e.Institution), Year = OrNull(e.Year) })],
            [.. facts.Projects.Where(p => Stated(p.Name))],
            [.. facts.Certifications.Where(Stated)],
            [.. facts.Achievements.Where(Stated)]);
    }
}

/// <summary>Tells whether a name occurs in a text, tolerating differences in spacing and punctuation.</summary>
public partial class StatedText(string text)
{
    private readonly string _compact = Compact(text);

    public bool Contains(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        value = value.Trim();

        // Short names need whole-word matching: "Java" is not stated by "JavaScript", nor "C" by "C#".
        if (value.Length <= 4)
            return Regex.IsMatch(text, $@"(?<![A-Za-z0-9]){Regex.Escape(value)}(?![A-Za-z0-9+#])", RegexOptions.IgnoreCase);

        // Longer ones may differ in spacing and punctuation, because PDF text is often broken across lines.
        var compactValue = Compact(value);
        return compactValue.Length > 0 && _compact.Contains(compactValue, StringComparison.Ordinal);
    }

    private static string Compact(string value) => NoiseRegex().Replace(value, "").ToLowerInvariant();

    [GeneratedRegex(@"[^\p{L}\p{M}\p{N}+#]")]
    private static partial Regex NoiseRegex();
}
