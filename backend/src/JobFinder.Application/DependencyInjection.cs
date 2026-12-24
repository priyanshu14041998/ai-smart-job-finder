using JobFinder.Application.Admin;
using JobFinder.Application.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();
        return services;
    }
}
