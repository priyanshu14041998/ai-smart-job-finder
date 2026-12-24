using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JobFinder.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new InvalidOperationException("The authenticated principal has no 'sub' claim."));
}
