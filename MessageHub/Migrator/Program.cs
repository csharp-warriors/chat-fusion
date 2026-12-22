using ChatFusion.MessageHub.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ChatFusion.MessageHub.Migrator;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

var connectionString = builder.Configuration.GetConnectionString("MessageHub") ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:MessageHub");
await using var db = new HubDbContext(DatabaseConfiguration.CreateOptions(connectionString));
await db.Database.MigrateAsync();

Console.WriteLine("Миграции MessageHub применены");
