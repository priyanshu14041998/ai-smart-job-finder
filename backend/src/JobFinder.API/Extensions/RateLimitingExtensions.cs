using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace JobFinder.API.Extensions;

public static class RateLimitingExtensions
{
    /// <summary>Slows down password guessing. Counted per IP address.</summary>
    public const string AuthPolicy = "auth";

    /// <summary>Protects the AI quota, which all users share. Counted per user.</summary>
    public const string AiPolicy = "ai";

    public static IServiceCollection AddRequestRateLimiting(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthPolicy, context => PerMinute(
                context, context.Connection.RemoteIpAddress?.ToString() ?? "unknown", "AuthRequestsPerMinute", 10));
            options.AddPolicy(AiPolicy, context => PerMinute(
                context, context.User.GetUserId().ToString(), "AiRequestsPerMinute", 5));
        });

    private static RateLimitPartition<string> PerMinute(HttpContext context, string key, string setting, int fallback) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = context.RequestServices.GetRequiredService<IConfiguration>()
                .GetValue($"RateLimiting:{setting}", fallback),
            Window = TimeSpan.FromMinutes(1),
        });
}
