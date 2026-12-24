using JobFinder.Domain.Enums;

namespace JobFinder.Application.Jobs;

public record Candidate(
    IReadOnlySet<string> Skills, decimal? ExperienceYears, bool HasDegree,
    IReadOnlyList<string> PreferredLocations);

public record JobRequirements(
    IReadOnlyList<string> Skills, decimal? MinExperienceYears, bool AsksForDegree, string? Location, WorkMode? WorkMode);

/// <summary>A null part could not be compared, because the job or the candidate does not state it.</summary>
public record JobMatchDto(
    int Overall, int Skills, int? Experience, int? Education, int? Location,
    IReadOnlyList<string> MatchedSkills, IReadOnlyList<string> MissingSkills, IReadOnlyList<string> Reasons);

/// <summary>A transparent weighted estimate. Unknown parts are left out instead of counting for or against.</summary>
public static class JobMatcher
{
    private const int SkillsWeight = 55, ExperienceWeight = 25, EducationWeight = 10, LocationWeight = 10;

    // A job that names only one or two skills must not reach 100% on those alone.
    private const int MinSkillsForFullScore = 3;

    /// <summary>Returns null when the job names no recognizable skill, because then there is no basis for a score.</summary>
    public static JobMatchDto? Match(Candidate candidate, JobRequirements job)
    {
        if (job.Skills.Count == 0) return null;

        var matched = job.Skills.Where(candidate.Skills.Contains).ToList();
        var missing = job.Skills.Where(s => !candidate.Skills.Contains(s)).ToList();
        var skills = Percent(matched.Count, Math.Max(job.Skills.Count, MinSkillsForFullScore));
        var reasons = new List<string> { $"You have {matched.Count} of the {job.Skills.Count} skills named in this job." };

        int? experience = null;
        if (job.MinExperienceYears is { } needed)
        {
            if (candidate.ExperienceYears is { } years)
            {
                experience = years >= needed ? 100 : (int)Math.Max(0, 100 - (needed - years) * 25);
                reasons.Add(years >= needed
                    ? $"Your {years:0.#} years of experience meet the {needed:0.#} years asked for."
                    : $"The job asks for {needed:0.#} years of experience; you have {years:0.#}.");
            }
            else
            {
                reasons.Add($"The job asks for {needed:0.#} years of experience. Add yours to your preferences to compare it.");
            }
        }

        int? education = null;
        if (job.AsksForDegree)
        {
            education = candidate.HasDegree ? 100 : 0;
            reasons.Add(candidate.HasDegree
                ? "The job mentions a degree, and your resume lists one."
                : "The job mentions a degree, but none was found in your resume.");
        }

        int? location = null;
        if (candidate.PreferredLocations.Count > 0 && job.Location is not null)
        {
            var fits = job.WorkMode == WorkMode.Remote
                || candidate.PreferredLocations.Any(l => job.Location.Contains(l, StringComparison.OrdinalIgnoreCase));
            location = fits ? 100 : 0;
            reasons.Add(fits ? "The location fits your preferences." : $"{job.Location} is not one of your preferred locations.");
        }

        var parts = new (int? Score, int Weight)[]
        {
            (skills, SkillsWeight), (experience, ExperienceWeight), (education, EducationWeight), (location, LocationWeight),
        }.Where(p => p.Score is not null).ToList();
        var overall = (int)Math.Round(parts.Sum(p => p.Score!.Value * p.Weight) / (double)parts.Sum(p => p.Weight));

        return new JobMatchDto(overall, skills, experience, education, location, matched, missing, reasons);
    }

    private static int Percent(int part, int whole) => (int)Math.Round(100.0 * part / whole);
}
