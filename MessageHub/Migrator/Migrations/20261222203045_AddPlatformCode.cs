using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatFusion.MessageHub.Migrator.Migrations
{
    /// <inheritdoc />
    public partial class AddPlatformCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "code",
                schema: "hub",
                table: "platforms",
                type: "text",
                nullable: true);

            // Ранее имя платформы содержало значение channel, присланное адаптером.
            migrationBuilder.Sql("UPDATE hub.platforms SET code = name;");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                schema: "hub",
                table: "platforms",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_platforms_code",
                schema: "hub",
                table: "platforms",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_platforms_code",
                schema: "hub",
                table: "platforms");

            migrationBuilder.DropColumn(
                name: "code",
                schema: "hub",
                table: "platforms");
        }
    }
}
