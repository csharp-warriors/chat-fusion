using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatFusion.MessageHub.Migrator.Migrations
{
    /// <inheritdoc />
    public partial class SeedPlatforms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Миграция сохранена для совместимости с историей ранее созданных баз.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Существующие платформы могут использоваться чатами и сообщениями.
        }
    }
}
