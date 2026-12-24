using JobFinder.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JobFinder.Infrastructure.Security;

/// <summary>Uses ASP.NET Core Identity's salted PBKDF2 hasher without the rest of Identity.</summary>
public class PasswordHasher : IPasswordHasher
{
    private static readonly object NoUser = new();
    private readonly PasswordHasher<object> _inner = new();

    public string Hash(string password) => _inner.HashPassword(NoUser, password);

    public bool Verify(string passwordHash, string password) =>
        _inner.VerifyHashedPassword(NoUser, passwordHash, password) != PasswordVerificationResult.Failed;
}
