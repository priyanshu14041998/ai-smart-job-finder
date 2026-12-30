using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobFinder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHimalayas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "JobSources",
                columns: new[] { "Id", "BaseUrl", "CreatedAtUtc", "IsEnabled", "LastSyncedAtUtc", "Name", "Type", "UpdatedAtUtc" },
                values: new object[] { 11, "https://himalayas.app/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "Himalayas", "Aggregator", null });

            // Companies found on job sites get ids above this, so that later seeded companies never collide with them.
            migrationBuilder.Sql("DBCC CHECKIDENT ('Companies', RESEED, 100000);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
