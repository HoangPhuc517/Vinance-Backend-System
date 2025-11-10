using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_advertise_status : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Advertises");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Advertises",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Advertises");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Advertises",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
