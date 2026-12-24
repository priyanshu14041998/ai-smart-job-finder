using JobFinder.Application.Interfaces;
using JobFinder.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JobFinder.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters.ValidIssuer = jwt.Issuer;
                bearer.TokenValidationParameters.ValidAudience = jwt.Audience;
                bearer.TokenValidationParameters.IssuerSigningKey = TokenService.CreateSigningKey(jwt.Key);
                bearer.TokenValidationParameters.RoleClaimType = TokenService.RoleClaim;
                bearer.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Sub;
                bearer.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(30);
                bearer.Events = new JwtBearerEvents
                {
                    // One indexed lookup per request, so a deactivated user is locked out at once
                    // instead of when their token expires.
                    OnTokenValidated = async context =>
                    {
                        var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                        if (!await users.IsActiveAsync(context.Principal!.GetUserId(), context.HttpContext.RequestAborted))
                            context.Fail("The account is not active.");
                    },
                };
            });
        services.AddAuthorization();
        return services;
    }
}
