using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_attribute_for_Periodic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "PeriodicTransaction");

            migrationBuilder.AddColumn<int>(
                name: "CurrentRepetitionCount",
                table: "PeriodicTransaction",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int[]>(
                name: "DayOfWeeks",
                table: "PeriodicTransaction",
                type: "integer[]",
                nullable: false,
                defaultValue: new int[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentRepetitionCount",
                table: "PeriodicTransaction");

            migrationBuilder.DropColumn(
                name: "DayOfWeeks",
                table: "PeriodicTransaction");

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "PeriodicTransaction",
                type: "integer",
                nullable: true);
        }
    }
}
