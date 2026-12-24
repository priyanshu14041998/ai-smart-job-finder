using System.Text.RegularExpressions;
using JobFinder.Application.Jobs;
using JobFinder.Application.Resumes;

namespace JobFinder.Application.Tailoring;

/// <summary>
/// Removes statements from a tailored resume that the original resume and the candidate's own answers do not support:
/// unknown skills, employers, qualifications and dates, and sentences with new numbers or technologies.
/// </summary>
public static partial class TailoredContentChecker
{
    public static (ResumeContent Content, List<string> Removed) Check(ResumeContent content, string source)
    {
        var removed = new List<string>();
        var stated = new StatedText(source);
        var knownSkills = SkillCatalog.WithImplied(SkillCatalog.Find(source));
        var knownNumbers = Numbers(source);

        bool Supported(string sentence) =>
            Numbers(sentence).IsSubsetOf(knownNumbers) && SkillCatalog.Find(sentence).All(knownSkills.Contains);
        string? KeepSentence(string? sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence) || Supported(sentence)) return sentence;
            removed.Add(sentence);
            return null;
        }
        List<string> KeepNames(IEnumerable<string> names, Func<string, bool> isKnown)
        {
            var groups = names.ToLookup(isKnown);
            removed.AddRange(groups[false]);
            return [.. groups[true].Distinct(StringComparer.OrdinalIgnoreCase)];
        }
        List<ResumeEntry> KeepEntries(IEnumerable<ResumeEntry> entries, Func<ResumeEntry, bool> isKnown)
        {
            var kept = new List<ResumeEntry>();
            foreach (var entry in entries)
            {
                if (!isKnown(entry))
                {
                    removed.Add(string.Join(", ", new[] { entry.Title, entry.Subtitle }.Where(s => !string.IsNullOrWhiteSpace(s))));
                    continue;
                }
                kept.Add(entry with
                {
                    Subtitle = stated.Contains(entry.Subtitle) ? entry.Subtitle : null,
                    Period = entry.Period is not null && Numbers(entry.Period).IsSubsetOf(knownNumbers) ? entry.Period : null,
                    Bullets = [.. entry.Bullets.Select(KeepSentence).OfType<string>()],
                });
            }
            return kept;
        }

        var result = new ResumeContent(
            content.FullName,
            KeepSentence(content.Headline),
            KeepNames(content.Contact, stated.Contains),
            KeepSentence(content.Summary),
            KeepNames(content.Skills, s => stated.Contains(s) || knownSkills.Contains(s)),
            KeepEntries(content.Experience, e => stated.Contains(e.Title) && (e.Subtitle is null || stated.Contains(e.Subtitle))),
            KeepEntries(content.Projects, e => stated.Contains(e.Title)),
            KeepEntries(content.Education, e => stated.Contains(e.Title)),
            KeepNames(content.Certifications, stated.Contains));
        return (result, removed);
    }

    private static HashSet<string> Numbers(string text) =>
        [.. NumberRegex().Matches(text.Replace(",", "")).Select(m => m.Value)];

    [GeneratedRegex(@"\d+(\.\d+)?")]
    private static partial Regex NumberRegex();
}
