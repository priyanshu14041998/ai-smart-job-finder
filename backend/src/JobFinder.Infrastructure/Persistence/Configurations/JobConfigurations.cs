using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobFinder.Infrastructure.Persistence.Configurations;

internal class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> b)
    {
        b.Property(x => x.Name).HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.WebsiteUrl).HasMaxLength(500);
        b.Property(x => x.CareersUrl).HasMaxLength(500);
        b.Property(x => x.Headquarters).HasMaxLength(200);
        b.HasIndex(x => x.Name).IsUnique();
        b.HasMany(x => x.Categories).WithMany(x => x.Companies).UsingEntity(j =>
        {
            j.ToTable("CompanyCategoryAssignments");
            j.HasData(CompanySeed.CategoryAssignments);
        });
        b.Property(x => x.JobBoardToken).HasMaxLength(100);
        b.HasOne(x => x.JobSource).WithMany().HasForeignKey(x => x.JobSourceId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(CompanySeed.Companies);
    }
}

internal class CompanyCategoryConfiguration : IEntityTypeConfiguration<CompanyCategory>
{
    public void Configure(EntityTypeBuilder<CompanyCategory> b)
    {
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Description).HasMaxLength(300);
        b.HasIndex(x => x.Name).IsUnique();
        b.HasData(SeedData.CompanyCategories);
    }
}

internal class JobSourceConfiguration : IEntityTypeConfiguration<JobSource>
{
    public void Configure(EntityTypeBuilder<JobSource> b)
    {
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.BaseUrl).HasMaxLength(500);
        b.HasIndex(x => x.Name).IsUnique();
        b.HasData(SeedData.JobSources);
    }
}

internal class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> b)
    {
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Jobs_Experience",
                "[MinExperienceYears] >= 0 AND [MaxExperienceYears] >= 0 AND [MaxExperienceYears] >= [MinExperienceYears]");
            t.HasCheckConstraint("CK_Jobs_Salary",
                "[SalaryMin] >= 0 AND [SalaryMax] >= 0 AND [SalaryMax] >= [SalaryMin]");
        });
        b.Property(x => x.ExternalId).HasMaxLength(200);
        b.Property(x => x.Title).HasMaxLength(200);
        b.Property(x => x.Location).HasMaxLength(200);
        b.Property(x => x.EducationRequirement).HasMaxLength(500);
        b.Property(x => x.MinExperienceYears).HasPrecision(4, 1);
        b.Property(x => x.MaxExperienceYears).HasPrecision(4, 1);
        b.Property(x => x.SalaryMin).HasPrecision(18, 2);
        b.Property(x => x.SalaryMax).HasPrecision(18, 2);
        b.Property(x => x.SalaryCurrency).HasMaxLength(3).IsUnicode(false).IsFixedLength();
        b.Property(x => x.ApplyUrl).HasMaxLength(2000);
        b.HasIndex(x => new { x.JobSourceId, x.ExternalId }).IsUnique().HasFilter("[ExternalId] IS NOT NULL");
        // Holds all that ranking and filtering need, so that they do not read the long descriptions.
        b.HasIndex(x => new { x.IsActive, x.PostedAtUtc }).IncludeProperties(x => new
        {
            x.IsHidden, x.CompanyId, x.JobSourceId, x.Title, x.Location, x.WorkMode, x.MinExperienceYears, x.EducationRequirement,
        });
        b.HasOne(x => x.Company).WithMany(x => x.Jobs).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.JobSource).WithMany().HasForeignKey(x => x.JobSourceId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal class JobSkillConfiguration : IEntityTypeConfiguration<JobSkill>
{
    public void Configure(EntityTypeBuilder<JobSkill> b)
    {
        b.HasKey(x => new { x.JobId, x.SkillId });
        b.HasOne(x => x.Job).WithMany(x => x.JobSkills).HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal class JobMatchConfiguration : IEntityTypeConfiguration<JobMatch>
{
    public void Configure(EntityTypeBuilder<JobMatch> b)
    {
        b.ToTable(t => t.HasCheckConstraint("CK_JobMatches_Scores",
            "[SkillsScore] BETWEEN 0 AND 100 AND [ExperienceScore] BETWEEN 0 AND 100 AND [EducationScore] BETWEEN 0 AND 100 " +
            "AND [LocationScore] BETWEEN 0 AND 100 AND [OverallScore] BETWEEN 0 AND 100"));
        b.HasIndex(x => new { x.ResumeId, x.JobId }).IsUnique();
        b.HasIndex(x => new { x.ResumeId, x.OverallScore });
        b.HasOne(x => x.Resume).WithMany().HasForeignKey(x => x.ResumeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Job).WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class JobSearchConfiguration : IEntityTypeConfiguration<JobSearch>
{
    public void Configure(EntityTypeBuilder<JobSearch> b)
    {
        b.Property(x => x.Query).HasMaxLength(100);
        b.HasIndex(x => new { x.UserId, x.SearchedAtUtc });
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class SavedJobConfiguration : IEntityTypeConfiguration<SavedJob>
{
    public void Configure(EntityTypeBuilder<SavedJob> b)
    {
        b.HasKey(x => new { x.UserId, x.JobId });
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Job).WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class AppliedJobConfiguration : IEntityTypeConfiguration<AppliedJob>
{
    public void Configure(EntityTypeBuilder<AppliedJob> b)
    {
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.HasIndex(x => new { x.UserId, x.JobId }).IsUnique();
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        // Jobs with applications are deactivated, not deleted, so a user's history survives.
        b.HasOne(x => x.Job).WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
        // NoAction: SQL Server rejects a second cascade path from Users.
        b.HasOne(x => x.CustomizedResume).WithMany().HasForeignKey(x => x.CustomizedResumeId).OnDelete(DeleteBehavior.NoAction);
    }
}
