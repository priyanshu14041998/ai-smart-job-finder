using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobFinder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreCompanies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "CareersUrl", "CreatedAtUtc", "Description", "Headquarters", "IsActive", "JobBoardToken", "JobSourceId", "Name", "UpdatedAtUtc", "WebsiteUrl" },
                values: new object[,]
                {
                    { 73, "https://jobs.lever.co/safe", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "safe", 8, "Safe Security", null, null },
                    { 74, "https://jobs.lever.co/netomi", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "netomi", 8, "Netomi", null, null },
                    { 75, "https://jobs.lever.co/acceldata", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "acceldata", 8, "Acceldata", null, null },
                    { 76, "https://jobs.lever.co/matillion", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "matillion", 8, "Matillion", null, null },
                    { 77, "https://jobs.lever.co/nium", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "nium", 8, "Nium", null, null },
                    { 78, "https://jobs.lever.co/sonatype", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sonatype", 8, "Sonatype", null, null },
                    { 79, "https://jobs.lever.co/sysdig", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sysdig", 8, "Sysdig", null, null },
                    { 80, "https://job-boards.greenhouse.io/truefoundry", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "truefoundry", 7, "TrueFoundry", null, null },
                    { 81, "https://job-boards.greenhouse.io/nexla", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "nexla", 7, "Nexla", null, null },
                    { 82, "https://job-boards.greenhouse.io/startree", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "startree", 7, "StarTree", null, null },
                    { 83, "https://job-boards.greenhouse.io/seekout", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "seekout", 7, "SeekOut", null, null },
                    { 84, "https://job-boards.greenhouse.io/zoomrx", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "zoomrx", 7, "ZoomRx", null, null },
                    { 85, "https://job-boards.greenhouse.io/togetherai", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "togetherai", 7, "Together AI", null, null },
                    { 86, "https://job-boards.greenhouse.io/glance", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "glance", 7, "Glance", null, null },
                    { 87, "https://job-boards.greenhouse.io/gleanwork", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "gleanwork", 7, "Glean", null, null },
                    { 88, "https://job-boards.greenhouse.io/harnessinc", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "harnessinc", 7, "Harness", null, null },
                    { 89, "https://job-boards.greenhouse.io/zenoti", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "zenoti", 7, "Zenoti", null, null },
                    { 90, "https://job-boards.greenhouse.io/fivetran", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "fivetran", 7, "Fivetran", null, null },
                    { 91, "https://job-boards.greenhouse.io/6sense", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "6sense", 7, "6sense", null, null },
                    { 92, "https://job-boards.greenhouse.io/singlestore", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "singlestore", 7, "SingleStore", null, null },
                    { 93, "https://job-boards.greenhouse.io/starburst", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "starburst", 7, "Starburst", null, null },
                    { 94, "https://job-boards.greenhouse.io/sambanovasystems", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sambanovasystems", 7, "SambaNova", null, null },
                    { 95, "https://job-boards.greenhouse.io/tenstorrent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "tenstorrent", 7, "Tenstorrent", null, null },
                    { 96, "https://job-boards.greenhouse.io/mixpanel", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "mixpanel", 7, "Mixpanel", null, null },
                    { 97, "https://job-boards.greenhouse.io/neo4j", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "neo4j", 7, "Neo4j", null, null },
                    { 98, "https://job-boards.greenhouse.io/braze", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "braze", 7, "Braze", null, null },
                    { 99, "https://job-boards.greenhouse.io/nebius", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "nebius", 7, "Nebius", null, null },
                    { 100, "https://job-boards.greenhouse.io/jfrog", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "jfrog", 7, "JFrog", null, null },
                    { 101, "https://job-boards.greenhouse.io/smartsheet", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "smartsheet", 7, "Smartsheet", null, null },
                    { 102, "https://job-boards.greenhouse.io/five9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "five9", 7, "Five9", null, null },
                    { 103, "https://job-boards.greenhouse.io/wizinc", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "wizinc", 7, "Wiz", null, null },
                    { 104, "https://job-boards.greenhouse.io/anthropic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "anthropic", 7, "Anthropic", null, null },
                    { 105, "https://job-boards.greenhouse.io/coinbase", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "coinbase", 7, "Coinbase", null, null },
                    { 106, "https://job-boards.greenhouse.io/airbnb", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "airbnb", 7, "Airbnb", null, null },
                    { 107, "https://careers.smartrecruiters.com/SWIGGY", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "SWIGGY", 9, "Swiggy", null, null },
                    { 108, "https://careers.smartrecruiters.com/ixigo", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "ixigo", 9, "ixigo", null, null },
                    { 109, "https://careers.smartrecruiters.com/Wise", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Wise", 9, "Wise", null, null }
                });

            migrationBuilder.InsertData(
                table: "JobSources",
                columns: new[] { "Id", "BaseUrl", "CreatedAtUtc", "IsEnabled", "LastSyncedAtUtc", "Name", "Type", "UpdatedAtUtc" },
                values: new object[] { 10, "https://api.ashbyhq.com/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "Ashby", "Api", null });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "CareersUrl", "CreatedAtUtc", "Description", "Headquarters", "IsActive", "JobBoardToken", "JobSourceId", "Name", "UpdatedAtUtc", "WebsiteUrl" },
                values: new object[,]
                {
                    { 55, "https://jobs.ashbyhq.com/sarvam", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sarvam", 10, "Sarvam AI", null, null },
                    { 56, "https://jobs.ashbyhq.com/rezolv", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "rezolv", 10, "Rezolv", null, null },
                    { 57, "https://jobs.ashbyhq.com/atlan", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "atlan", 10, "Atlan", null, null },
                    { 58, "https://jobs.ashbyhq.com/signoz", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "signoz", 10, "SigNoz", null, null },
                    { 59, "https://jobs.ashbyhq.com/smallest", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "smallest", 10, "Smallest.ai", null, null },
                    { 60, "https://jobs.ashbyhq.com/lyzr", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "lyzr", 10, "Lyzr", null, null },
                    { 61, "https://jobs.ashbyhq.com/bolna", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "bolna", 10, "Bolna", null, null },
                    { 62, "https://jobs.ashbyhq.com/spotdraft", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "spotdraft", 10, "SpotDraft", null, null },
                    { 63, "https://jobs.ashbyhq.com/anyscale", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "anyscale", 10, "Anyscale", null, null },
                    { 64, "https://jobs.ashbyhq.com/d-matrix", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "d-matrix", 10, "d-Matrix", null, null },
                    { 65, "https://jobs.ashbyhq.com/cerebras", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "cerebras", 10, "Cerebras", null, null },
                    { 66, "https://jobs.ashbyhq.com/cloudbees", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "cloudbees", 10, "CloudBees", null, null },
                    { 67, "https://jobs.ashbyhq.com/temporal", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "temporal", 10, "Temporal", null, null },
                    { 68, "https://jobs.ashbyhq.com/clickhouse", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "clickhouse", 10, "ClickHouse", null, null },
                    { 69, "https://jobs.ashbyhq.com/airwallex", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "airwallex", 10, "Airwallex", null, null },
                    { 70, "https://jobs.ashbyhq.com/snowflake", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "snowflake", 10, "Snowflake", null, null },
                    { 71, "https://jobs.ashbyhq.com/openai", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "openai", 10, "OpenAI", null, null },
                    { 72, "https://jobs.ashbyhq.com/thoughtworks", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "thoughtworks", 10, "Thoughtworks", null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyCategoryAssignments",
                columns: new[] { "CategoriesId", "CompaniesId" },
                values: new object[,]
                {
                    { 1, 101 },
                    { 1, 102 },
                    { 1, 103 },
                    { 1, 104 },
                    { 1, 105 },
                    { 1, 106 },
                    { 1, 107 },
                    { 1, 109 },
                    { 2, 76 },
                    { 2, 77 },
                    { 2, 78 },
                    { 2, 79 },
                    { 2, 86 },
                    { 2, 87 },
                    { 2, 88 },
                    { 2, 89 },
                    { 2, 90 },
                    { 2, 91 },
                    { 2, 92 },
                    { 2, 93 },
                    { 2, 94 },
                    { 2, 95 },
                    { 2, 96 },
                    { 2, 97 },
                    { 2, 98 },
                    { 2, 99 },
                    { 2, 100 },
                    { 2, 108 },
                    { 3, 73 },
                    { 3, 74 },
                    { 3, 75 },
                    { 3, 80 },
                    { 3, 81 },
                    { 3, 82 },
                    { 3, 83 },
                    { 3, 84 },
                    { 3, 85 },
                    { 4, 73 },
                    { 4, 74 },
                    { 4, 75 },
                    { 4, 76 },
                    { 4, 77 },
                    { 4, 78 },
                    { 4, 79 },
                    { 4, 80 },
                    { 4, 81 },
                    { 4, 82 },
                    { 4, 83 },
                    { 4, 85 },
                    { 4, 86 },
                    { 4, 87 },
                    { 4, 88 },
                    { 4, 89 },
                    { 4, 90 },
                    { 4, 91 },
                    { 4, 92 },
                    { 4, 93 },
                    { 4, 94 },
                    { 4, 95 },
                    { 4, 96 },
                    { 4, 97 },
                    { 4, 98 },
                    { 4, 99 },
                    { 4, 100 },
                    { 4, 101 },
                    { 4, 102 },
                    { 4, 103 },
                    { 4, 104 },
                    { 4, 105 },
                    { 4, 106 },
                    { 4, 107 },
                    { 4, 108 },
                    { 4, 109 },
                    { 5, 84 },
                    { 1, 69 },
                    { 1, 70 },
                    { 1, 71 },
                    { 1, 72 },
                    { 2, 65 },
                    { 2, 66 },
                    { 2, 67 },
                    { 2, 68 },
                    { 3, 55 },
                    { 3, 56 },
                    { 3, 57 },
                    { 3, 58 },
                    { 3, 59 },
                    { 3, 60 },
                    { 3, 61 },
                    { 3, 62 },
                    { 3, 63 },
                    { 3, 64 },
                    { 4, 55 },
                    { 4, 56 },
                    { 4, 57 },
                    { 4, 58 },
                    { 4, 59 },
                    { 4, 60 },
                    { 4, 61 },
                    { 4, 62 },
                    { 4, 63 },
                    { 4, 64 },
                    { 4, 65 },
                    { 4, 66 },
                    { 4, 67 },
                    { 4, 68 },
                    { 4, 69 },
                    { 4, 70 },
                    { 4, 71 },
                    { 5, 72 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 69 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 70 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 71 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 72 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 101 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 102 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 103 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 104 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 105 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 106 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 107 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 109 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 65 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 66 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 67 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 68 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 76 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 77 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 78 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 79 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 86 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 87 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 88 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 89 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 90 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 91 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 92 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 93 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 94 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 95 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 96 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 97 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 98 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 99 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 100 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 108 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 55 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 56 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 57 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 58 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 59 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 60 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 61 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 62 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 63 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 64 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 73 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 74 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 75 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 80 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 81 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 82 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 83 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 84 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 85 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 55 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 56 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 57 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 58 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 59 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 60 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 61 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 62 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 63 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 64 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 65 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 66 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 67 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 68 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 69 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 70 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 71 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 73 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 74 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 75 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 76 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 77 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 78 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 79 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 80 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 81 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 82 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 83 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 85 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 86 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 87 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 88 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 89 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 90 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 91 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 92 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 93 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 94 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 95 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 96 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 97 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 98 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 99 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 100 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 101 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 102 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 103 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 104 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 105 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 106 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 107 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 108 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 109 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 72 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 84 });

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
