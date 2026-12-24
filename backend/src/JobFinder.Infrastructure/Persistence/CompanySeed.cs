using JobFinder.Domain.Entities;

namespace JobFinder.Infrastructure.Persistence;

/// <summary>
/// Starting set of companies whose official career pages have a public feed and list jobs in India.
/// Categories are our own rough classification; admins can change them.
/// </summary>
internal static class CompanySeed
{
    private const int Mnc = 1, Mid = 2, Startup = 3, Product = 4, Service = 5;
    private const int Greenhouse = 7, Lever = 8, SmartRecruiters = 9;

    private record Entry(string Name, int SourceId, string Token, int Size, int Model);

    // Append only: the position determines the id.
    private static readonly Entry[] Entries =
    [
        new("Nagarro", SmartRecruiters, "Nagarro1", Mnc, Service),
        new("Bosch", SmartRecruiters, "BoschGroup", Mnc, Product),
        new("Experian", SmartRecruiters, "Experian", Mnc, Service),
        new("NielsenIQ", SmartRecruiters, "NielsenIQ", Mnc, Service),
        new("Sutherland", SmartRecruiters, "Sutherland", Mnc, Service),
        new("Endava", SmartRecruiters, "Endava", Mnc, Service),
        new("Version 1", SmartRecruiters, "Version1", Mid, Service),
        new("Freshworks", SmartRecruiters, "Freshworks", Mid, Product),
        new("Western Digital", SmartRecruiters, "WesternDigital", Mnc, Product),
        new("Grab", SmartRecruiters, "Grab", Mnc, Product),
        new("Ubisoft", SmartRecruiters, "Ubisoft2", Mnc, Product),
        new("Collabera", SmartRecruiters, "Collabera2", Mnc, Service),
        new("Okta", Greenhouse, "okta", Mnc, Product),
        new("MongoDB", Greenhouse, "mongodb", Mnc, Product),
        new("Zscaler", Greenhouse, "zscaler", Mnc, Product),
        new("Pure Storage", Greenhouse, "purestorage", Mnc, Product),
        new("Databricks", Greenhouse, "databricks", Mnc, Product),
        new("Stripe", Greenhouse, "stripe", Mnc, Product),
        new("Rubrik", Greenhouse, "rubrik", Mnc, Product),
        new("Coupang", Greenhouse, "coupang", Mnc, Product),
        new("Celonis", Greenhouse, "celonis", Mnc, Product),
        new("GitLab", Greenhouse, "gitlab", Mnc, Product),
        new("Twilio", Greenhouse, "twilio", Mnc, Product),
        new("Elastic", Greenhouse, "elastic", Mnc, Product),
        new("Commvault", Greenhouse, "commvault", Mnc, Product),
        new("Toast", Greenhouse, "toast", Mnc, Product),
        new("Datadog", Greenhouse, "datadog", Mnc, Product),
        new("New Relic", Greenhouse, "newrelic", Mid, Product),
        new("Samsara", Greenhouse, "samsara", Mid, Product),
        new("Netskope", Greenhouse, "netskope", Mid, Product),
        new("HighRadius", Greenhouse, "highradius", Mid, Product),
        new("InMobi", Greenhouse, "inmobi", Mid, Product),
        new("PubMatic", Greenhouse, "pubmatic", Mid, Product),
        new("Tide", Greenhouse, "tide", Mid, Product),
        new("Razorpay", Greenhouse, "razorpaysoftwareprivatelimited", Mid, Product),
        new("Truecaller", Greenhouse, "truecaller", Mid, Product),
        new("Groww", Greenhouse, "groww", Mid, Product),
        new("Sumo Logic", Greenhouse, "sumologic", Mid, Product),
        new("Druva", Greenhouse, "druva", Mid, Product),
        new("Turing", Greenhouse, "turing", Mid, Service),
        new("Sigmoid", Greenhouse, "sigmoid", Startup, Service),
        new("HackerRank", Greenhouse, "hackerrank", Startup, Product),
        new("Yugabyte", Greenhouse, "yugabyte", Startup, Product),
        new("Observe.AI", Greenhouse, "observeai", Startup, Product),
        new("Paytm", Lever, "paytm", Mid, Product),
        new("Meesho", Lever, "meesho", Mid, Product),
        new("Veeva Systems", Lever, "veeva", Mnc, Product),
        new("Zeta", Lever, "zeta", Mid, Product),
        new("CRED", Lever, "cred", Mid, Product),
        new("Hevo Data", Lever, "hevodata", Startup, Product),
        new("Mindtickle", Lever, "mindtickle", Startup, Product),
        new("Level AI", Lever, "levelai", Startup, Product),
        new("FamPay", Lever, "fampay", Startup, Product),
        new("Egen", Lever, "egen", Startup, Service),
    ];

    public static readonly Company[] Companies = [.. Entries.Select((e, i) => new Company
    {
        Id = i + 1, Name = e.Name, JobSourceId = e.SourceId, JobBoardToken = e.Token,
        CareersUrl = e.SourceId switch
        {
            Greenhouse => $"https://job-boards.greenhouse.io/{e.Token}",
            Lever => $"https://jobs.lever.co/{e.Token}",
            _ => $"https://careers.smartrecruiters.com/{e.Token}",
        },
        CreatedAtUtc = SeedData.CreatedAt,
    })];

    /// <summary>Rows of the join table; property names are EF's shadow foreign keys.</summary>
    public static readonly object[] CategoryAssignments = [.. Entries.SelectMany((e, i) => new object[]
    {
        new { CategoriesId = e.Size, CompaniesId = i + 1 },
        new { CategoriesId = e.Model, CompaniesId = i + 1 },
    })];
}
