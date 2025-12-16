using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_gmailmessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GmailSettings");

            migrationBuilder.DropColumn(
                name: "Attachments",
                table: "GmailMessages");

            migrationBuilder.DropColumn(
                name: "Bodies",
                table: "GmailMessages");

            migrationBuilder.RenameColumn(
                name: "ReceivedTime",
                table: "GmailMessages",
                newName: "TransactionDate");

            migrationBuilder.RenameIndex(
                name: "IX_GmailMessages_ReceivedTime",
                table: "GmailMessages",
                newName: "IX_GmailMessages_TransactionDate");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "GmailMessages",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "GmailMessages",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "GmailMessages",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "GmailMessages");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "GmailMessages");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "GmailMessages");

            migrationBuilder.RenameColumn(
                name: "TransactionDate",
                table: "GmailMessages",
                newName: "ReceivedTime");

            migrationBuilder.RenameIndex(
                name: "IX_GmailMessages_TransactionDate",
                table: "GmailMessages",
                newName: "IX_GmailMessages_ReceivedTime");

            migrationBuilder.AddColumn<string>(
                name: "Attachments",
                table: "GmailMessages",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Bodies",
                table: "GmailMessages",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "GmailSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    BlackList = table.Column<List<string>>(type: "text[]", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    CreatedTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedBy = table.Column<string>(type: "text", nullable: true),
                    LastUpdatedTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SyncFromDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    WhiteList = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmailSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmailSettings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GmailSettings_UserId",
                table: "GmailSettings",
                column: "UserId",
                unique: true);
        }
    }
}
