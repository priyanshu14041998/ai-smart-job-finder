using JobFinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobFinder.Infrastructure.Persistence.Configurations;

internal class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> b)
    {
        b.Property(x => x.OriginalFileName).HasMaxLength(255);
        b.Property(x => x.StoredFileName).HasMaxLength(100);
        b.Property(x => x.ContentType).HasMaxLength(100);
        b.HasIndex(x => x.StoredFileName).IsUnique();
        b.HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        // At most one primary resume per user.
        b.HasIndex(x => x.UserId).IsUnique().HasFilter("[IsPrimary] = 1").HasDatabaseName("UX_Resumes_UserId_Primary");
        b.HasOne(x => x.User).WithMany(x => x.Resumes).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class ResumeAnalysisConfiguration : IEntityTypeConfiguration<ResumeAnalysis>
{
    public void Configure(EntityTypeBuilder<ResumeAnalysis> b)
    {
        b.ToTable(t => t.HasCheckConstraint("CK_ResumeAnalysis_Scores",
            "[OverallScore] BETWEEN 0 AND 100 AND [AtsScore] BETWEEN 0 AND 100"));
        b.Property(x => x.TotalExperienceYears).HasPrecision(4, 1);
        b.Property(x => x.AiModel).HasMaxLength(100);
        b.HasIndex(x => new { x.ResumeId, x.CreatedAtUtc });
        b.HasOne(x => x.Resume).WithMany(x => x.Analyses).HasForeignKey(x => x.ResumeId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal class CustomizedResumeConfiguration : IEntityTypeConfiguration<CustomizedResume>
{
    public void Configure(EntityTypeBuilder<CustomizedResume> b)
    {
        b.Property(x => x.TargetJobTitle).HasMaxLength(200);
        b.Property(x => x.TargetCompanyName).HasMaxLength(200);
        b.HasOne(x => x.Resume).WithMany().HasForeignKey(x => x.ResumeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Job).WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.SetNull);
    }
}
