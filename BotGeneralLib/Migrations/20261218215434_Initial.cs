using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BotGeneralLib.Migrations;

/// <inheritdoc />
public partial class _20261218215434_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Persons",
            columns: table => new
            {
                PersonId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Username = table.Column<string>(type: "TEXT", nullable: true),
                FirstName = table.Column<string>(type: "TEXT", nullable: false),
                LastName = table.Column<string>(type: "TEXT", nullable: true),
                ChatId = table.Column<long>(type: "INTEGER", nullable: false),
                TelegramUserId = table.Column<long>(type: "INTEGER", nullable: false),
                IsMuted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Persons", x => x.PersonId);
                table.UniqueConstraint("AK_Persons_ChatId", x => x.ChatId);
            });

        migrationBuilder.CreateTable(
            name: "Messages",
            columns: table => new
            {
                MessageId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                MessageText = table.Column<string>(type: "TEXT", nullable: false),
                DataContentsPaths = table.Column<string>(type: "TEXT", nullable: true),
                ChatId = table.Column<long>(type: "INTEGER", nullable: false),
                Role = table.Column<string>(type: "TEXT", nullable: false),
                TelegramMessageId = table.Column<int>(type: "INTEGER", nullable: true),
                CratedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Messages", x => x.MessageId);
                table.ForeignKey(
                    name: "FK_Messages_Persons_ChatId",
                    column: x => x.ChatId,
                    principalTable: "Persons",
                    principalColumn: "ChatId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ChatId",
            table: "Messages",
            column: "ChatId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Messages");

        migrationBuilder.DropTable(
            name: "Persons");
    }
}
