using JobFinder.Application.Jobs;
using JobFinder.Application.Tailoring;
using JobFinder.Domain.Enums;

namespace JobFinder.Tests;

public class JobRulesTests
{
    [Theory]
    [InlineData("Experience with C#, .NET and SQL Server", "C#,.NET,SQL,SQL Server")]
    [InlineData("C++ developer", "C++")]
    [InlineData("JavaScript only", "JavaScript")]
    [InlineData("Languages: Go, Rust", "Go,Rust")]
    [InlineData("We go far and react quickly, and excel in spring", "")]
    [InlineData("Node JS / ReactJS / RESTful services", "Node.js,React,REST APIs")]
    public void Skills_are_found_as_whole_words(string text, string expected) =>
        Assert.Equal(expected.Split(',', StringSplitOptions.RemoveEmptyEntries).Order(), SkillCatalog.Find(text).Order());

    [Fact]
    public void A_framework_implies_its_platform_but_not_the_reverse()
    {
        Assert.Contains(".NET", SkillCatalog.WithImplied(["ASP.NET Core"]));
        Assert.DoesNotContain("ASP.NET Core", SkillCatalog.WithImplied([".NET"]));
    }

    [Theory]
    [InlineData("3+ years of experience", 3.0, null)]
    [InlineData("Needs 3 - 5 yrs in Java", 3.0, 5.0)]
    [InlineData("2 to 4 years", 2.0, 4.0)]
    [InlineData("Founded 25 years ago. At least 4 years required", 4.0, null)]
    [InlineData("A great place to work", null, null)]
    public void Experience_is_read_from_text(string text, double? min, double? max) =>
        Assert.Equal(((decimal?)min, (decimal?)max), JobTextParser.Experience(text));

    [Theory]
    [InlineData("Bangalore, Karnataka", "Bengaluru")]
    [InlineData("Secunderabad", "Hyderabad")]
    [InlineData("Pune / Gurgaon", "Pune, Gurugram")]
    [InlineData("Remote - India", "India")]
    [InlineData("Indianapolis, IN", null)]
    [InlineData(null, null)]
    public void Only_indian_locations_are_kept(string? text, string? expected) => Assert.Equal(expected, JobTextParser.IndianLocation(text));

    [Theory]
    [InlineData("Senior Software Engineer", true)]
    [InlineData("QA Analyst", true)]
    [InlineData("Sales Engineer", false)]
    [InlineData("Mechanical Engineer", false)]
    [InlineData("Office Manager", false)]
    public void Only_it_roles_are_kept(string title, bool expected) => Assert.Equal(expected, JobTextParser.IsItRole(title));

    [Fact]
    public void Match_weighs_its_parts_and_explains_them()
    {
        var match = JobMatcher.Match(
            new Candidate(new HashSet<string> { "C#", "SQL" }, 2, HasDegree: true, ["Pune"]),
            new JobRequirements(["C#", "SQL", "Docker", "Azure"], 4, AsksForDegree: true, "Bengaluru", WorkMode.OnSite))!;

        Assert.Equal((50, 50, 100, 0), (match.Skills, match.Experience, match.Education, match.Location));
        Assert.Equal(50, match.Overall); // 50*.55 + 50*.25 + 100*.10 + 0*.10
        Assert.Equal(["Docker", "Azure"], match.MissingSkills);
        Assert.Equal(4, match.Reasons.Count);
    }

    [Fact]
    public void Unknown_parts_do_not_count_and_one_skill_is_not_a_perfect_match()
    {
        var candidate = new Candidate(new HashSet<string> { "C#" }, null, false, []);

        var match = JobMatcher.Match(candidate, new JobRequirements(["C#"], 3, false, "Pune", null))!;

        Assert.Equal((33, null, null, null), (match.Overall, match.Experience, match.Education, match.Location));
        Assert.Null(JobMatcher.Match(candidate, new JobRequirements([], 3, true, "Pune", null)));
    }

    [Fact]
    public void Tailored_content_keeps_only_what_the_source_supports()
    {
        var source = string.Join('\n', TestResumes.Lines);
        var content = new ResumeContent(
            "Asha Verma", null, ["Pune"], "Engineer skilled in Terraform.", [".NET", "SQL Server", "Azure"],
            [new("Software Engineer", "Contoso Ltd", "2015 - 2024", ["Worked with JavaScript.", "Led 12 people."])],
            [new("Secret Project", null, null, [])], [], []);

        var (kept, removed) = TailoredContentChecker.Check(content, source);

        Assert.Null(kept.Summary);
        Assert.Equal([".NET", "SQL Server"], kept.Skills); // .NET follows from ASP.NET Core.
        Assert.Null(kept.Experience[0].Period);
        Assert.Equal(["Worked with JavaScript."], kept.Experience[0].Bullets);
        Assert.Empty(kept.Projects);
        Assert.Contains("Secret Project", removed);
        Assert.Contains("Azure", removed);
    }
}
