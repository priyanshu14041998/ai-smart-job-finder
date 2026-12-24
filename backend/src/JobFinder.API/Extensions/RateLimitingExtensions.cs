using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace JobFinder.API.Extensions;

public static class RateLimitingExtensions
{
    public const string AuthPolicy = "auth";

    /// <summary>Slows down password guessing: a fixed number of sign-in attempts per minute and IP address.</summary>
    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = context.RequestServices.GetRequiredService<IConfiguration>()
                        .GetValue("RateLimiting:AuthRequestsPerMinute", 10),
                    Window = TimeSpan.FromMinutes(1),
                }));
        });
}
