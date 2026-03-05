using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone.api.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketFieldsToCountry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastReviewedUtc",
                table: "Countries",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Countries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReadinessScore",
                table: "Countries",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RiskLevel",
                table: "Countries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Countries",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastReviewedUtc",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "ReadinessScore",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "RiskLevel",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Countries");
        }
    }
}
