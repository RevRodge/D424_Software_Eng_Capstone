using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Capstone.api.Migrations
{
    /// <inheritdoc />
    public partial class AddCountrySeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Code", "Gdp", "LastReviewedUtc", "Name", "Notes", "Population", "ReadinessScore", "Region", "RiskLevel", "Status" },
                values: new object[,]
                {
                    { 1, "USA", 25400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8161), "United States", "Mature market", 341800000L, 90, "North America", "Low", "Open" },
                    { 2, "CAN", 2100000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8166), "Canada", "Stable economy", 38000000L, 88, "North America", "Low", "Open" },
                    { 3, "DEU", 4200000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8168), "Germany", "Strong industrial base", 83000000L, 87, "Europe", "Low", "Open" },
                    { 4, "JPN", 5000000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8169), "Japan", "Advanced infrastructure", 125000000L, 85, "Asia", "Low", "Open" },
                    { 5, "BRA", 1800000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8171), "Brazil", "Growing but volatile", 214000000L, 65, "South America", "Medium", "Watch" },
                    { 6, "IND", 3400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8172), "India", "High growth potential", 1400000000L, 70, "Asia", "Medium", "Watch" },
                    { 7, "MEX", 1400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8173), "Mexico", "Strong trade ties", 126000000L, 68, "North America", "Medium", "Watch" },
                    { 8, "ZAF", 400000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8174), "South Africa", "Regional hub", 60000000L, 60, "Africa", "Medium", "Watch" },
                    { 9, "AFG", 20000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8175), "Afghanistan", "High instability", 40000000L, 20, "Asia", "High", "Restricted" },
                    { 10, "HTI", 14000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8177), "Haiti", "Infrastructure challenges", 11000000L, 25, "Caribbean", "High", "Restricted" },
                    { 11, "SSD", 7000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8178), "South Sudan", "Conflict zone", 11000000L, 15, "Africa", "High", "Restricted" },
                    { 12, "SGP", 470000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8179), "Singapore", "Top-tier readiness", 6000000L, 95, "Asia", "Low", "Open" },
                    { 13, "ARG", 600000m, new DateTime(2026, 3, 19, 18, 51, 18, 133, DateTimeKind.Utc).AddTicks(8180), "Argentina", "Economic instability", 45000000L, 55, "South America", "High", "Watch" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 13);
        }
    }
}
