using JobFinder.Domain.Entities;

namespace JobFinder.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}

public record AccessToken(string Value, DateTime ExpiresAtUtc);
public record NewRefreshToken(string Value, string Hash, DateTime ExpiresAtUtc);

public interface ITokenService
{
    AccessToken CreateAccessToken(User user, IEnumerable<string> roles);
    NewRefreshToken CreateRefreshToken();
    string HashRefreshToken(string token);
}
