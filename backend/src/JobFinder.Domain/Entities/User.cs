namespace JobFinder.Domain.Entities;

public class User : BaseEntity
{
    public required string FullName { get; set; }

    /// <summary>Always stored trimmed and lower-case.</summary>
    public required string Email { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAtUtc { get; set; }

    public UserProfile? Profile { get; set; }
    public UserPreference? Preference { get; set; }
    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; } = [];
    public ICollection<Resume> Resumes { get; } = [];
    public ICollection<UserSkill> UserSkills { get; } = [];
}

public class Role : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}

public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public DateTime AssignedAtUtc { get; set; }
}

/// <summary>A signed-in browser session. Only the SHA-256 hash of the token is stored.</summary>
public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string TokenHash { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }

    public bool IsActiveAt(DateTime utcNow) => RevokedAtUtc is null && ExpiresAtUtc > utcNow;
}

public class UserProfile : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? CurrentCompany { get; set; }
    public string? HighestEducation { get; set; }
    public decimal? TotalExperienceYears { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? PortfolioUrl { get; set; }
}
