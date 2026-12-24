using JobFinder.Domain.Enums;

namespace JobFinder.Domain.Entities;

public class Skill : BaseEntity
{
    public required string Name { get; set; }
    public SkillCategory Category { get; set; }
}

public class UserSkill
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public decimal? YearsOfExperience { get; set; }
    public SkillSource Source { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
