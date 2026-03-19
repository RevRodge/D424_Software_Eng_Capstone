using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Capstone.api.Migrations
{
    /// <inheritdoc />
    public partial class AddCountrySeedData1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "US", 27000000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Large established market with strong purchasing power.", 331000000L, 85, "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "CA", 2100000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Stable regulatory environment and strong trade ties.", 40000000L, 82, "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "MX", 1600000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mexico", "Large consumer base but regulatory complexity.", 129000000L, 70, "North America", "Medium", "Researching" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "Status" },
                values: new object[] { "GB", 3200000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "United Kingdom", "High GDP and established distribution infrastructure.", 67000000L, 88, "Europe", "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "DE", 4500000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Germany", "Strong industrial sector and logistics networks.", 83000000L, 90, "Europe", "Low", "Approved" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "FR", 3000000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "France", "High purchasing power and developed market.", 65000000L, 84, "Europe", "Low", "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "ES", 1500000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Spain", "Growing consumer demand in several sectors.", 48000000L, 78, "Europe", "Low", "Researching" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "Status" },
                values: new object[] { "IT", 2200000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Italy", "Large economy but regional regulatory variation.", 59000000L, 76, "Europe", "Researching" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "NL", 1000000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Netherlands", "Major European logistics hub.", 17500000L, 91, "Europe", "Low", "Approved" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "SE", 600000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sweden", "Strong innovation economy and infrastructure.", 10500000L, 87, "Europe", "Low", "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "JP", 4200000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Japan", "Advanced economy and strong technology adoption.", 123000000L, 92, "Asia", "Low", "Approved" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "KR", 1700000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "South Korea", "Highly connected market with strong infrastructure.", 52000000L, 89, "Shortlisted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "IN", 3500000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "India", "Massive population but regulatory hurdles.", 1420000000L, 75, "Asia", "Medium", "Researching" });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[,]
                {
                    { 14, "SG", 460000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Singapore", "Extremely business-friendly regulatory environment.", 5900000L, 95, "Asia", "Low", "Approved" },
                    { 15, "AU", 1700000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Australia", "Stable economy and favorable regulatory climate.", 26000000L, 83, "Oceania", "Low", "Shortlisted" },
                    { 16, "BR", 2100000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brazil", "Large consumer base with economic volatility.", 203000000L, 72, "South America", "Medium", "Researching" },
                    { 17, "AR", 600000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Argentina", "Economic instability increases investment risk.", 45000000L, 65, "South America", "High", "OnHold" },
                    { 18, "CL", 300000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chile", "Stable economy with strong trade partnerships.", 19000000L, 80, "South America", "Low", "Shortlisted" },
                    { 19, "ZA", 400000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "South Africa", "Gateway market for the African region.", 60000000L, 68, "Africa", "Medium", "Researching" },
                    { 20, "EG", 470000000000m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Egypt", "Large population but infrastructure challenges.", 110000000L, 66, "Africa", "Medium", "Researching" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "USA", 25400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8161), "Mature market", 341800000L, 90, "Open" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "CAN", 2100000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8166), "Stable economy", 38000000L, 88, "Open" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "DEU", 4200000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8168), "Germany", "Strong industrial base", 83000000L, 87, "Europe", "Low", "Open" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "Status" },
                values: new object[] { "JPN", 5000000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8169), "Japan", "Advanced infrastructure", 125000000L, 85, "Asia", "Open" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "BRA", 1800000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8171), "Brazil", "Growing but volatile", 214000000L, 65, "South America", "Medium", "Watch" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "IND", 3400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8172), "India", "High growth potential", 1400000000L, 70, "Asia", "Medium", "Watch" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "MEX", 1400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8173), "Mexico", "Strong trade ties", 126000000L, 68, "North America", "Medium", "Watch" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "Status" },
                values: new object[] { "ZAF", 400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8174), "South Africa", "Regional hub", 60000000L, 60, "Africa", "Watch" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "AFG", 20000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8175), "Afghanistan", "High instability", 40000000L, 20, "Asia", "High", "Restricted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "HTI", 14000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8177), "Haiti", "Infrastructure challenges", 11000000L, 25, "Caribbean", "High", "Restricted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "SSD", 7000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8178), "South Sudan", "Conflict zone", 11000000L, 15, "Africa", "High", "Restricted" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Status" },
                values: new object[] { "SGP", 470000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8179), "Singapore", "Top-tier readiness", 6000000L, 95, "Open" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[] { "ARG", 600000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8180), "Argentina", "Economic instability", 45000000L, 55, "South America", "High", "Watch" });
        }
    }
}
