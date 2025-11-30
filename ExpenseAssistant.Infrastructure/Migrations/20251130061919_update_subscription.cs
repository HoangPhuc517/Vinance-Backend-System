using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_subscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FeaturePermissions",
                table: "Subscriptions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "OcrUsageCount",
                table: "Memberships",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "OcrUsageMonth",
                table: "Memberships",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FeaturePermissions",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "OcrUsageCount",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "OcrUsageMonth",
                table: "Memberships");
        }
    }
}
