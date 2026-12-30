using JobFinder.Application.Admin;
using JobFinder.Application.Assistant;
using JobFinder.Application.Interfaces;
using JobFinder.Infrastructure.Ai;
using JobFinder.Infrastructure.Files;
using JobFinder.Infrastructure.Jobs;
using JobFinder.Infrastructure.Persistence;
using JobFinder.Infrastructure.Persistence.Repositories;
using JobFinder.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobFinder.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
            config.GetConnectionString("Default")
                ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured."),
            sql => sql.EnableRetryOnFailure()));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<DbInitializer>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IResumeRepository, ResumeRepository>();
        services.AddScoped<IAdminStatsRepository, AdminStatsRepository>();

        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<IResumeTextExtractor, ResumeTextExtractor>();

        services.AddOptions<GeminiOptions>()
            .Bind(config.GetSection(GeminiOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
        services.AddHttpClient<GeminiClient>(http =>
        {
            http.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            http.Timeout = TimeSpan.FromSeconds(90);
        });
        services.AddScoped<IResumeAnalyzer, GeminiResumeAnalyzer>();
        services.AddScoped<IResumeTailor, GeminiResumeTailor>();
        services.AddScoped<ICareerAssistant, GeminiCareerAssistant>();
        services.AddSingleton<IResumePdfRenderer, ResumePdfRenderer>();
        services.AddScoped<ITailoredResumeRepository, TailoredResumeRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IAdminCatalogService, AdminCatalogService>();

        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IJobSyncService, JobSyncService>();
        services.AddHostedService<JobSyncWorker>();
        AddJobBoard<GreenhouseClient>(services);
        AddJobBoard<LeverClient>(services);
        AddJobBoard<SmartRecruitersClient>(services);
        AddJobBoard<AshbyClient>(services);
        services.AddHttpClient<IJobAggregatorClient, HimalayasClient>(http => http.Timeout = TimeSpan.FromSeconds(60));
        if (config["Jooble:ApiKey"] is { Length: > 0 } joobleKey)
        {
            services.AddSingleton(new JoobleKey(joobleKey));
            services.AddHttpClient<IJobAggregatorClient, JoobleClient>(nameof(JoobleClient), http => http.Timeout = TimeSpan.FromSeconds(60));
        }

        services.AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }

    private static void AddJobBoard<T>(IServiceCollection services) where T : class, IJobBoardClient
    {
        services.AddHttpClient<T>(http => http.Timeout = TimeSpan.FromSeconds(60))
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AutomaticDecompression = System.Net.DecompressionMethods.All });
        services.AddTransient<IJobBoardClient>(sp => sp.GetRequiredService<T>());
    }
}
