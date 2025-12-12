using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_lastHistoryId_to_gmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LastHistoryId",
                table: "Gmails",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Bodies",
                table: "GmailMessages",
                type: "text",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AlterColumn<string>(
                name: "Attachments",
                table: "GmailMessages",
                type: "text",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AddColumn<string>(
                name: "messageId",
                table: "GmailMessages",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_GmailMessages_GmailId_messageId",
                table: "GmailMessages",
                columns: new[] { "GmailId", "messageId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GmailMessages_GmailId_messageId",
                table: "GmailMessages");

            migrationBuilder.DropColumn(
                name: "LastHistoryId",
                table: "Gmails");

            migrationBuilder.DropColumn(
                name: "messageId",
                table: "GmailMessages");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Bodies",
                table: "GmailMessages",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Attachments",
                table: "GmailMessages",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
