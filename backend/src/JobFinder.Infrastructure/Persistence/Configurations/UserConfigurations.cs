using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobFinder.Infrastructure.Persistence.Configurations;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(x => x.FullName).HasMaxLength(100);
        b.Property(x => x.Email).HasMaxLength(256);
        b.Property(x => x.PasswordHash).HasMaxLength(256);
        b.HasIndex(x => x.Email).IsUnique();
        b.HasIndex(x => x.CreatedAtUtc);
    }
}

internal class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.Property(x => x.Name).HasMaxLength(50);
        b.Property(x => x.Description).HasMaxLength(200);
        b.HasIndex(x => x.Name).IsUnique();
        b.HasData(SeedData.Roles);
    }
}

internal class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> b)
    {
        b.HasKey(x => new { x.UserId, x.RoleId });
        b.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.Property(x => x.TokenHash).HasMaxLength(64).IsUnicode(false);
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasOne(x => x.User).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> b)
    {
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Headline).HasMaxLength(200);
        b.Property(x => x.Summary).HasMaxLength(4000);
        b.Property(x => x.City).HasMaxLength(100);
        b.Property(x => x.Country).HasMaxLength(100);
        b.Property(x => x.CurrentCompany).HasMaxLength(200);
        b.Property(x => x.HighestEducation).HasMaxLength(200);
        b.Property(x => x.TotalExperienceYears).HasPrecision(4, 1);
        b.Property(x => x.LinkedInUrl).HasMaxLength(500);
        b.Property(x => x.GitHubUrl).HasMaxLength(500);
        b.Property(x => x.PortfolioUrl).HasMaxLength(500);
        b.HasOne(x => x.User).WithOne(x => x.Profile).HasForeignKey<UserProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class UserPreferenceConfiguration : IEntityTypeConfiguration<UserPreference>
{
    public void Configure(EntityTypeBuilder<UserPreference> b)
    {
        b.Property(x => x.ExpectedSalaryMin).HasPrecision(18, 2);
        b.Property(x => x.SalaryCurrency).HasMaxLength(3).IsUnicode(false).IsFixedLength();
        b.HasOne(x => x.User).WithOne(x => x.Preference).HasForeignKey<UserPreference>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> b)
    {
        b.Property(x => x.Name).HasMaxLength(100);
        b.HasIndex(x => x.Name).IsUnique();
    }
}

internal class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
{
    public void Configure(EntityTypeBuilder<UserSkill> b)
    {
        b.HasKey(x => new { x.UserId, x.SkillId });
        b.Property(x => x.YearsOfExperience).HasPrecision(4, 1);
        b.HasOne(x => x.User).WithMany(x => x.UserSkills).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal class AiConversationHistoryConfiguration : IEntityTypeConfiguration<AiConversationHistory>
{
    public void Configure(EntityTypeBuilder<AiConversationHistory> b)
    {
        b.HasIndex(x => new { x.ConversationId, x.Id });
        b.HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
