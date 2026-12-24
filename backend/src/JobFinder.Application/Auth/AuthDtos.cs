using System.ComponentModel.DataAnnotations;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Auth;

public record RegisterRequest(
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128)] string Password);

public record UserDto(int Id, string FullName, string Email, IReadOnlyList<string> Roles, DateTime CreatedAtUtc)
{
    public static UserDto From(User user) => new(
        user.Id, user.FullName, user.Email,
        [.. user.UserRoles.Select(ur => ur.Role.Name).Order()],
        user.CreatedAtUtc);
}

public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, UserDto User);

/// <summary>A signed-in session. The refresh token goes into an HttpOnly cookie, never into the response body.</summary>
public record AuthSession(AuthResponse Response, string RefreshToken, DateTime RefreshTokenExpiresAtUtc);
