using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobFinder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddJooble : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "JobSources",
                columns: new[] { "Id", "BaseUrl", "CreatedAtUtc", "IsEnabled", "LastSyncedAtUtc", "Name", "Type", "UpdatedAtUtc" },
                values: new object[] { 12, "https://in.jooble.org/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "Jooble", "Aggregator", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
