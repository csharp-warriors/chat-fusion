using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatFusion.MessageHub.Migrator.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "hub");

            migrationBuilder.CreateTable(
                name: "chats",
                schema: "hub",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_chats", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "platforms",
                schema: "hub",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_platforms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "chat_platforms",
                schema: "hub",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_chat_id = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_chat_platforms", x => x.id);
                    table.ForeignKey(
                        name: "fk_chat_platforms_chats_chat_id",
                        column: x => x.chat_id,
                        principalSchema: "hub",
                        principalTable: "chats",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_chat_platforms_platforms_platform_id",
                        column: x => x.platform_id,
                        principalSchema: "hub",
                        principalTable: "platforms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_platforms",
                schema: "hub",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    platform_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_user_id = table.Column<string>(type: "text", nullable: false),
                    username = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_platforms", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_platforms_platforms_platform_id",
                        column: x => x.platform_id,
                        principalSchema: "hub",
                        principalTable: "platforms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                schema: "hub",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_platform_id = table.Column<Guid>(type: "uuid", nullable: true),
                    origin_platform_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "text", nullable: true),
                    reply_to_message_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_messages", x => x.id);
                    table.ForeignKey(
                        name: "fk_messages_chats_chat_id",
                        column: x => x.chat_id,
                        principalSchema: "hub",
                        principalTable: "chats",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_messages_messages_reply_to_message_id",
                        column: x => x.reply_to_message_id,
                        principalSchema: "hub",
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_messages_platforms_origin_platform_id",
                        column: x => x.origin_platform_id,
                        principalSchema: "hub",
                        principalTable: "platforms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_messages_user_platforms_user_platform_id",
                        column: x => x.user_platform_id,
                        principalSchema: "hub",
                        principalTable: "user_platforms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "message_platforms",
                schema: "hub",
                columns: table => new
                {
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_platform_id = table.Column<Guid>(type: "uuid", nullable: false),
                    external_message_id = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    last_error = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_message_platforms", x => new { x.message_id, x.chat_platform_id });
                    table.ForeignKey(
                        name: "fk_message_platforms_chat_platforms_chat_platform_id",
                        column: x => x.chat_platform_id,
                        principalSchema: "hub",
                        principalTable: "chat_platforms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_message_platforms_messages_message_id",
                        column: x => x.message_id,
                        principalSchema: "hub",
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_chat_platforms_chat_id",
                schema: "hub",
                table: "chat_platforms",
                column: "chat_id");

            migrationBuilder.CreateIndex(
                name: "ix_chat_platforms_platform_id_external_chat_id",
                schema: "hub",
                table: "chat_platforms",
                columns: new[] { "platform_id", "external_chat_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_message_platforms_chat_platform_id_external_message_id",
                schema: "hub",
                table: "message_platforms",
                columns: new[] { "chat_platform_id", "external_message_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_messages_chat_id",
                schema: "hub",
                table: "messages",
                column: "chat_id");

            migrationBuilder.CreateIndex(
                name: "ix_messages_origin_platform_id",
                schema: "hub",
                table: "messages",
                column: "origin_platform_id");

            migrationBuilder.CreateIndex(
                name: "ix_messages_reply_to_message_id",
                schema: "hub",
                table: "messages",
                column: "reply_to_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_messages_user_platform_id",
                schema: "hub",
                table: "messages",
                column: "user_platform_id");

            migrationBuilder.CreateIndex(
                name: "ix_platforms_name",
                schema: "hub",
                table: "platforms",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_platforms_platform_id_external_user_id",
                schema: "hub",
                table: "user_platforms",
                columns: new[] { "platform_id", "external_user_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "message_platforms",
                schema: "hub");

            migrationBuilder.DropTable(
                name: "chat_platforms",
                schema: "hub");

            migrationBuilder.DropTable(
                name: "messages",
                schema: "hub");

            migrationBuilder.DropTable(
                name: "chats",
                schema: "hub");

            migrationBuilder.DropTable(
                name: "user_platforms",
                schema: "hub");

            migrationBuilder.DropTable(
                name: "platforms",
                schema: "hub");
        }
    }
}
