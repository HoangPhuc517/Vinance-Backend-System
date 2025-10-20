using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSavingGoalIdToTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SavingGoalId",
                table: "Transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SavingGoalId",
                table: "Transactions",
                column: "SavingGoalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_SavingGoals_SavingGoalId",
                table: "Transactions",
                column: "SavingGoalId",
                principalTable: "SavingGoals",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_SavingGoals_SavingGoalId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_SavingGoalId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SavingGoalId",
                table: "Transactions");
        }
    }
}
