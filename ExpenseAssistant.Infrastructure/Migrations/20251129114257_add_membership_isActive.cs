using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_membership_isActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Memberships",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Memberships");
        }
    }
}
