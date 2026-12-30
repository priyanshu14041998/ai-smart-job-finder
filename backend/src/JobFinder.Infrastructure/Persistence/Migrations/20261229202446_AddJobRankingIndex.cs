using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobFinder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddJobRankingIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jobs_IsActive_PostedAtUtc",
                table: "Jobs");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_IsActive_PostedAtUtc",
                table: "Jobs",
                columns: new[] { "IsActive", "PostedAtUtc" })
                .Annotation("SqlServer:Include", new[] { "IsHidden", "CompanyId", "JobSourceId", "Title", "Location", "WorkMode", "MinExperienceYears", "EducationRequirement" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jobs_IsActive_PostedAtUtc",
                table: "Jobs");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_IsActive_PostedAtUtc",
                table: "Jobs",
                columns: new[] { "IsActive", "PostedAtUtc" });
        }
    }
}
