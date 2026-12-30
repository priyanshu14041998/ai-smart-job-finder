using JobFinder.Domain.Constants;
using JobFinder.Domain.Entities;
using JobFinder.Domain.Enums;

namespace JobFinder.Infrastructure.Persistence;

/// <summary>Reference data that ships with the schema. Values must be constant, or every migration would change them.</summary>
internal static class SeedData
{
    internal static readonly DateTime CreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Role[] Roles =
    [
        new() { Id = 1, Name = RoleNames.Admin, Description = "Manages users, companies, jobs and sources", CreatedAtUtc = CreatedAt },
        new() { Id = 2, Name = RoleNames.User, Description = "Job seeker", CreatedAtUtc = CreatedAt },
    ];

    public static readonly CompanyCategory[] CompanyCategories =
    [
        new() { Id = 1, Name = "MNC", Type = CompanyCategoryType.Size, Description = "Multinational companies", CreatedAtUtc = CreatedAt },
        new() { Id = 2, Name = "Mid-Sized", Type = CompanyCategoryType.Size, Description = "Mid-sized companies", CreatedAtUtc = CreatedAt },
        new() { Id = 3, Name = "Startup", Type = CompanyCategoryType.Size, Description = "Startups and small companies", CreatedAtUtc = CreatedAt },
        new() { Id = 4, Name = "Product-Based", Type = CompanyCategoryType.BusinessModel, Description = "Build and sell their own products", CreatedAtUtc = CreatedAt },
        new() { Id = 5, Name = "Service-Based", Type = CompanyCategoryType.BusinessModel, Description = "Deliver IT services to clients", CreatedAtUtc = CreatedAt },
    ];

    // LinkedIn, Naukri and Indeed offer no open job-search API, so they are links that open a search on their own site.
    public static readonly JobSource[] JobSources =
    [
        new() { Id = 1, Name = "Manual", Type = JobSourceType.Manual, IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 2, Name = "Company Career Page", Type = JobSourceType.CompanyPortal, IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 3, Name = "LinkedIn", Type = JobSourceType.SearchLink, BaseUrl = "https://www.linkedin.com/jobs/search/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 4, Name = "Naukri", Type = JobSourceType.SearchLink, BaseUrl = "https://www.naukri.com/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 5, Name = "Indeed", Type = JobSourceType.SearchLink, BaseUrl = "https://www.indeed.com/jobs", IsEnabled = true, CreatedAtUtc = CreatedAt },
        // Official career pages, read through the public APIs these recruiting systems provide for that purpose.
        new() { Id = 7, Name = JobSourceNames.Greenhouse, Type = JobSourceType.Api, BaseUrl = "https://boards-api.greenhouse.io/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 8, Name = JobSourceNames.Lever, Type = JobSourceType.Api, BaseUrl = "https://api.lever.co/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 9, Name = JobSourceNames.SmartRecruiters, Type = JobSourceType.Api, BaseUrl = "https://api.smartrecruiters.com/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 10, Name = JobSourceNames.Ashby, Type = JobSourceType.Api, BaseUrl = "https://api.ashbyhq.com/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        // A job site that lists many companies and allows others to show its jobs, with a link back.
        new() { Id = 11, Name = JobSourceNames.Himalayas, Type = JobSourceType.Aggregator, BaseUrl = "https://himalayas.app/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        // Used only when Jooble:ApiKey is set.
        new() { Id = 12, Name = JobSourceNames.Jooble, Type = JobSourceType.Aggregator, BaseUrl = "https://in.jooble.org/", IsEnabled = true, CreatedAtUtc = CreatedAt },
        new() { Id = 6, Name = "Google Jobs", Type = JobSourceType.SearchLink, BaseUrl = "https://www.google.com/search", IsEnabled = true, CreatedAtUtc = CreatedAt },
    ];
}
