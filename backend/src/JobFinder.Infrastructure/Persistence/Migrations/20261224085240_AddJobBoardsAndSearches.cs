using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobFinder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddJobBoardsAndSearches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobBoardToken",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobSourceId",
                table: "Companies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobSearches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Query = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SearchedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSearches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobSearches_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "JobSources",
                columns: new[] { "Id", "BaseUrl", "CreatedAtUtc", "IsEnabled", "LastSyncedAtUtc", "Name", "Type", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 7, "https://boards-api.greenhouse.io/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "Greenhouse", "Api", null },
                    { 8, "https://api.lever.co/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "Lever", "Api", null },
                    { 9, "https://api.smartrecruiters.com/", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, "SmartRecruiters", "Api", null }
                });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "CareersUrl", "CreatedAtUtc", "Description", "Headquarters", "IsActive", "JobBoardToken", "JobSourceId", "Name", "UpdatedAtUtc", "WebsiteUrl" },
                values: new object[,]
                {
                    { 1, "https://careers.smartrecruiters.com/Nagarro1", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Nagarro1", 9, "Nagarro", null, null },
                    { 2, "https://careers.smartrecruiters.com/BoschGroup", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "BoschGroup", 9, "Bosch", null, null },
                    { 3, "https://careers.smartrecruiters.com/Experian", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Experian", 9, "Experian", null, null },
                    { 4, "https://careers.smartrecruiters.com/NielsenIQ", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "NielsenIQ", 9, "NielsenIQ", null, null },
                    { 5, "https://careers.smartrecruiters.com/Sutherland", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Sutherland", 9, "Sutherland", null, null },
                    { 6, "https://careers.smartrecruiters.com/Endava", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Endava", 9, "Endava", null, null },
                    { 7, "https://careers.smartrecruiters.com/Version1", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Version1", 9, "Version 1", null, null },
                    { 8, "https://careers.smartrecruiters.com/Freshworks", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Freshworks", 9, "Freshworks", null, null },
                    { 9, "https://careers.smartrecruiters.com/WesternDigital", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "WesternDigital", 9, "Western Digital", null, null },
                    { 10, "https://careers.smartrecruiters.com/Grab", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Grab", 9, "Grab", null, null },
                    { 11, "https://careers.smartrecruiters.com/Ubisoft2", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Ubisoft2", 9, "Ubisoft", null, null },
                    { 12, "https://careers.smartrecruiters.com/Collabera2", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "Collabera2", 9, "Collabera", null, null },
                    { 13, "https://job-boards.greenhouse.io/okta", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "okta", 7, "Okta", null, null },
                    { 14, "https://job-boards.greenhouse.io/mongodb", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "mongodb", 7, "MongoDB", null, null },
                    { 15, "https://job-boards.greenhouse.io/zscaler", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "zscaler", 7, "Zscaler", null, null },
                    { 16, "https://job-boards.greenhouse.io/purestorage", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "purestorage", 7, "Pure Storage", null, null },
                    { 17, "https://job-boards.greenhouse.io/databricks", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "databricks", 7, "Databricks", null, null },
                    { 18, "https://job-boards.greenhouse.io/stripe", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "stripe", 7, "Stripe", null, null },
                    { 19, "https://job-boards.greenhouse.io/rubrik", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "rubrik", 7, "Rubrik", null, null },
                    { 20, "https://job-boards.greenhouse.io/coupang", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "coupang", 7, "Coupang", null, null },
                    { 21, "https://job-boards.greenhouse.io/celonis", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "celonis", 7, "Celonis", null, null },
                    { 22, "https://job-boards.greenhouse.io/gitlab", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "gitlab", 7, "GitLab", null, null },
                    { 23, "https://job-boards.greenhouse.io/twilio", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "twilio", 7, "Twilio", null, null },
                    { 24, "https://job-boards.greenhouse.io/elastic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "elastic", 7, "Elastic", null, null },
                    { 25, "https://job-boards.greenhouse.io/commvault", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "commvault", 7, "Commvault", null, null },
                    { 26, "https://job-boards.greenhouse.io/toast", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "toast", 7, "Toast", null, null },
                    { 27, "https://job-boards.greenhouse.io/datadog", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "datadog", 7, "Datadog", null, null },
                    { 28, "https://job-boards.greenhouse.io/newrelic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "newrelic", 7, "New Relic", null, null },
                    { 29, "https://job-boards.greenhouse.io/samsara", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "samsara", 7, "Samsara", null, null },
                    { 30, "https://job-boards.greenhouse.io/netskope", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "netskope", 7, "Netskope", null, null },
                    { 31, "https://job-boards.greenhouse.io/highradius", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "highradius", 7, "HighRadius", null, null },
                    { 32, "https://job-boards.greenhouse.io/inmobi", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "inmobi", 7, "InMobi", null, null },
                    { 33, "https://job-boards.greenhouse.io/pubmatic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "pubmatic", 7, "PubMatic", null, null },
                    { 34, "https://job-boards.greenhouse.io/tide", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "tide", 7, "Tide", null, null },
                    { 35, "https://job-boards.greenhouse.io/razorpaysoftwareprivatelimited", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "razorpaysoftwareprivatelimited", 7, "Razorpay", null, null },
                    { 36, "https://job-boards.greenhouse.io/truecaller", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "truecaller", 7, "Truecaller", null, null },
                    { 37, "https://job-boards.greenhouse.io/groww", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "groww", 7, "Groww", null, null },
                    { 38, "https://job-boards.greenhouse.io/sumologic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sumologic", 7, "Sumo Logic", null, null },
                    { 39, "https://job-boards.greenhouse.io/druva", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "druva", 7, "Druva", null, null },
                    { 40, "https://job-boards.greenhouse.io/turing", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "turing", 7, "Turing", null, null },
                    { 41, "https://job-boards.greenhouse.io/sigmoid", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "sigmoid", 7, "Sigmoid", null, null },
                    { 42, "https://job-boards.greenhouse.io/hackerrank", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "hackerrank", 7, "HackerRank", null, null },
                    { 43, "https://job-boards.greenhouse.io/yugabyte", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "yugabyte", 7, "Yugabyte", null, null },
                    { 44, "https://job-boards.greenhouse.io/observeai", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "observeai", 7, "Observe.AI", null, null },
                    { 45, "https://jobs.lever.co/paytm", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "paytm", 8, "Paytm", null, null },
                    { 46, "https://jobs.lever.co/meesho", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "meesho", 8, "Meesho", null, null },
                    { 47, "https://jobs.lever.co/veeva", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "veeva", 8, "Veeva Systems", null, null },
                    { 48, "https://jobs.lever.co/zeta", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "zeta", 8, "Zeta", null, null },
                    { 49, "https://jobs.lever.co/cred", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "cred", 8, "CRED", null, null },
                    { 50, "https://jobs.lever.co/hevodata", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "hevodata", 8, "Hevo Data", null, null },
                    { 51, "https://jobs.lever.co/mindtickle", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "mindtickle", 8, "Mindtickle", null, null },
                    { 52, "https://jobs.lever.co/levelai", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "levelai", 8, "Level AI", null, null },
                    { 53, "https://jobs.lever.co/fampay", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "fampay", 8, "FamPay", null, null },
                    { 54, "https://jobs.lever.co/egen", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, "egen", 8, "Egen", null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyCategoryAssignments",
                columns: new[] { "CategoriesId", "CompaniesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 9 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 1, 13 },
                    { 1, 14 },
                    { 1, 15 },
                    { 1, 16 },
                    { 1, 17 },
                    { 1, 18 },
                    { 1, 19 },
                    { 1, 20 },
                    { 1, 21 },
                    { 1, 22 },
                    { 1, 23 },
                    { 1, 24 },
                    { 1, 25 },
                    { 1, 26 },
                    { 1, 27 },
                    { 1, 47 },
                    { 2, 7 },
                    { 2, 8 },
                    { 2, 28 },
                    { 2, 29 },
                    { 2, 30 },
                    { 2, 31 },
                    { 2, 32 },
                    { 2, 33 },
                    { 2, 34 },
                    { 2, 35 },
                    { 2, 36 },
                    { 2, 37 },
                    { 2, 38 },
                    { 2, 39 },
                    { 2, 40 },
                    { 2, 45 },
                    { 2, 46 },
                    { 2, 48 },
                    { 2, 49 },
                    { 3, 41 },
                    { 3, 42 },
                    { 3, 43 },
                    { 3, 44 },
                    { 3, 50 },
                    { 3, 51 },
                    { 3, 52 },
                    { 3, 53 },
                    { 3, 54 },
                    { 4, 2 },
                    { 4, 8 },
                    { 4, 9 },
                    { 4, 10 },
                    { 4, 11 },
                    { 4, 13 },
                    { 4, 14 },
                    { 4, 15 },
                    { 4, 16 },
                    { 4, 17 },
                    { 4, 18 },
                    { 4, 19 },
                    { 4, 20 },
                    { 4, 21 },
                    { 4, 22 },
                    { 4, 23 },
                    { 4, 24 },
                    { 4, 25 },
                    { 4, 26 },
                    { 4, 27 },
                    { 4, 28 },
                    { 4, 29 },
                    { 4, 30 },
                    { 4, 31 },
                    { 4, 32 },
                    { 4, 33 },
                    { 4, 34 },
                    { 4, 35 },
                    { 4, 36 },
                    { 4, 37 },
                    { 4, 38 },
                    { 4, 39 },
                    { 4, 42 },
                    { 4, 43 },
                    { 4, 44 },
                    { 4, 45 },
                    { 4, 46 },
                    { 4, 47 },
                    { 4, 48 },
                    { 4, 49 },
                    { 4, 50 },
                    { 4, 51 },
                    { 4, 52 },
                    { 4, 53 },
                    { 5, 1 },
                    { 5, 3 },
                    { 5, 4 },
                    { 5, 5 },
                    { 5, 6 },
                    { 5, 7 },
                    { 5, 12 },
                    { 5, 40 },
                    { 5, 41 },
                    { 5, 54 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Companies_JobSourceId",
                table: "Companies",
                column: "JobSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_JobSearches_UserId_SearchedAtUtc",
                table: "JobSearches",
                columns: new[] { "UserId", "SearchedAtUtc" });

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_JobSources_JobSourceId",
                table: "Companies",
                column: "JobSourceId",
                principalTable: "JobSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_JobSources_JobSourceId",
                table: "Companies");

            migrationBuilder.DropTable(
                name: "JobSearches");

            migrationBuilder.DropIndex(
                name: "IX_Companies_JobSourceId",
                table: "Companies");

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 11 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 12 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 13 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 14 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 15 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 16 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 17 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 18 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 19 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 20 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 21 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 22 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 23 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 24 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 25 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 26 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 27 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 1, 47 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 8 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 28 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 29 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 30 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 31 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 32 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 33 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 34 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 35 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 36 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 37 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 38 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 39 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 40 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 45 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 46 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 48 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 2, 49 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 41 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 42 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 43 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 44 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 50 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 51 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 52 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 53 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 3, 54 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 9 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 10 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 11 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 13 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 14 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 15 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 16 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 17 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 18 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 19 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 20 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 21 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 22 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 23 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 24 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 25 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 26 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 27 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 28 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 29 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 30 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 31 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 32 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 33 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 34 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 35 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 36 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 37 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 38 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 39 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 42 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 43 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 44 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 45 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 46 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 47 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 48 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 49 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 50 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 51 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 52 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 4, 53 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 7 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 40 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 41 });

            migrationBuilder.DeleteData(
                table: "CompanyCategoryAssignments",
                keyColumns: new[] { "CategoriesId", "CompaniesId" },
                keyValues: new object[] { 5, 54 });

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "JobBoardToken",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "JobSourceId",
                table: "Companies");
        }
    }
}
