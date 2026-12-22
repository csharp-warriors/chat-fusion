using Microsoft.EntityFrameworkCore;

namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Общие настройки подключения контекста Message Hub к PostgreSQL
/// </summary>
public static class HubDatabaseConfiguration
{
    /// <summary>
    /// Настраивает провайдер PostgreSQL, таблицу истории миграций и именование объектов
    /// </summary>
    /// <param name="options">Построитель настроек контекста</param>
    /// <param name="connectionString">Строка подключения к базе данных</param>
    /// <param name="migrationsAssembly">Имя сборки с миграциями; при отсутствии используется сборка контекста</param>
    public static void Configure(DbContextOptionsBuilder options, string connectionString, string? migrationsAssembly = null)
    {
        options.UseNpgsql(connectionString, npgsql => {
            npgsql.MigrationsHistoryTable("__ef_migrations_history", "hub");
            if (migrationsAssembly is not null)
            {
                npgsql.MigrationsAssembly(migrationsAssembly);
            }})
        .UseSnakeCaseNamingConvention();
    }
}
