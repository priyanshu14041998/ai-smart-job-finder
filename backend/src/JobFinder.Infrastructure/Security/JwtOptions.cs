using System.ComponentModel.DataAnnotations;

namespace JobFinder.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";

    [Required(ErrorMessage = "Jwt:Key is not configured. See 'First-time setup' in README.md.")]
    [MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters.")]
    public string Key { get; init; } = "";

    [Range(1, 1440)] public int AccessTokenMinutes { get; init; } = 15;
    [Range(1, 90)] public int RefreshTokenDays { get; init; } = 7;
}
