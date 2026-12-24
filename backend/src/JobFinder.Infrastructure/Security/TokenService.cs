using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JobFinder.Infrastructure.Security;

public class TokenService(IOptions<JwtOptions> options, TimeProvider clock) : ITokenService
{
    public const string RoleClaim = "role";
    private readonly JwtOptions _options = options.Value;

    public AccessToken CreateAccessToken(User user, IEnumerable<string> roles)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_options.AccessTokenMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                .. roles.Select(r => new Claim(RoleClaim, r)),
            ]),
            SigningCredentials = new SigningCredentials(CreateSigningKey(_options.Key), SecurityAlgorithms.HmacSha256),
        });
        return new AccessToken(token, expires);
    }

    public NewRefreshToken CreateRefreshToken()
    {
        var value = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
        return new NewRefreshToken(
            value, HashRefreshToken(value), clock.GetUtcNow().UtcDateTime.AddDays(_options.RefreshTokenDays));
    }

    // A fast hash is enough here: the input is 256 random bits, not a guessable password.
    public string HashRefreshToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static SymmetricSecurityKey CreateSigningKey(string key) => new(Encoding.UTF8.GetBytes(key));
}
