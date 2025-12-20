using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_walletid_to_saving : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WalletId",
                table: "SavingGoals",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SavingGoals_WalletId",
                table: "SavingGoals",
                column: "WalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_SavingGoals_Wallets_WalletId",
                table: "SavingGoals",
                column: "WalletId",
                principalTable: "Wallets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavingGoals_Wallets_WalletId",
                table: "SavingGoals");

            migrationBuilder.DropIndex(
                name: "IX_SavingGoals_WalletId",
                table: "SavingGoals");

            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "SavingGoals");
        }
    }
}
