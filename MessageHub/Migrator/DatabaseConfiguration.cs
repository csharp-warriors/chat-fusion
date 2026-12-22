using ChatFusion.MessageHub.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatFusion.MessageHub.Migrator;

/// <summary>
/// Настройки контекста базы данных для применения миграций
/// </summary>
internal static class DatabaseConfiguration
{
    /// <summary>
    /// Создаёт настройки контекста со сборкой мигратора
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных</param>
    /// <returns>Настройки контекста базы данных</returns>
    public static DbContextOptions<HubDbContext> CreateOptions(string connectionString)
    {
        var options = new DbContextOptionsBuilder<HubDbContext>();
        HubDatabaseConfiguration.Configure(options, connectionString, typeof(DatabaseConfiguration).Assembly.GetName().Name);
        return options.Options;
    }
}
