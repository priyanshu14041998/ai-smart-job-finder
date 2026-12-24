using JobFinder.Application.Auth;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Constants;
using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace JobFinder.Infrastructure.Persistence;

/// <summary>Applies migrations (when enabled) and creates the first admin from configuration.</summary>
public class DbInitializer(
    AppDbContext db, IPasswordHasher hasher, IConfiguration config, TimeProvider clock, ILogger<DbInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        if (config.GetValue<bool>("Database:MigrateOnStartup"))
            await db.Database.MigrateAsync(ct);

        await SeedAdminAsync(ct);
    }

    private async Task SeedAdminAsync(CancellationToken ct)
    {
        if (await db.UserRoles.AnyAsync(ur => ur.Role.Name == RoleNames.Admin, ct)) return;

        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No admin exists and SeedAdmin:Email / SeedAdmin:Password are not configured.");
            return;
        }

        email = AuthService.NormalizeEmail(email);
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            // Never promote an existing account: anyone could have registered with this address first.
            logger.LogError("Cannot create the admin: the SeedAdmin:Email address is already registered.");
            return;
        }

        var admin = new User
        {
            FullName = "Administrator",
            Email = email,
            PasswordHash = hasher.Hash(password),
            Profile = new UserProfile(),
        };
        admin.UserRoles.Add(new UserRole
        {
            Role = await db.Roles.SingleAsync(r => r.Name == RoleNames.Admin, ct),
            AssignedAtUtc = clock.GetUtcNow().UtcDateTime,
        });
        db.Users.Add(admin);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Created the initial admin account.");
    }
}
