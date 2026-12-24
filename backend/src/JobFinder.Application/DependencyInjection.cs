using JobFinder.Application.Admin;
using JobFinder.Application.Assistant;
using JobFinder.Application.Auth;
using JobFinder.Application.Jobs;
using JobFinder.Application.Profile;
using JobFinder.Application.Resumes;
using JobFinder.Application.Tailoring;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IResumeService, ResumeService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ITailoringService, TailoringService>();
        services.AddScoped<IAssistantService, AssistantService>();
        return services;
    }
}
