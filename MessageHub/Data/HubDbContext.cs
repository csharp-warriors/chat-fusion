using Microsoft.EntityFrameworkCore;

namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Контекст базы данных Message Hub
/// </summary>
/// <param name="options">Настройки контекста</param>
public sealed class HubDbContext(DbContextOptions<HubDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Платформы обмена сообщениями
    /// </summary>
    public DbSet<Platform> Platforms => Set<Platform>();
    /// <summary>
    /// Внутренние чаты
    /// </summary>
    public DbSet<Chat> Chats => Set<Chat>();
    /// <summary>
    /// Связи чатов с платформами
    /// </summary>
    public DbSet<ChatPlatform> ChatPlatforms => Set<ChatPlatform>();
    /// <summary>
    /// Учётные записи пользователей на платформах
    /// </summary>
    public DbSet<UserPlatform> UserPlatforms => Set<UserPlatform>();
    /// <summary>
    /// Сообщения внутренних чатов
    /// </summary>
    public DbSet<ChatMessage> Messages => Set<ChatMessage>();
    /// <summary>
    /// Представления сообщений на платформах
    /// </summary>
    public DbSet<MessagePlatform> MessagePlatforms => Set<MessagePlatform>();

    /// <summary>
    /// Настраивает схему, индексы и связи сущностей
    /// </summary>
    /// <param name="modelBuilder">Построитель модели EF Core</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("hub");
        modelBuilder.Entity<Platform>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Platform>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<ChatPlatform>().HasIndex(x => new { x.PlatformId, x.ExternalChatId }).IsUnique();
        modelBuilder.Entity<UserPlatform>().HasIndex(x => new { x.PlatformId, x.ExternalUserId }).IsUnique();
        modelBuilder.Entity<MessagePlatform>().HasKey(x => new { x.MessageId, x.ChatPlatformId });
        modelBuilder.Entity<MessagePlatform>().HasIndex(x => new { x.ChatPlatformId, x.ExternalMessageId }).IsUnique();
        modelBuilder.Entity<ChatMessage>().HasOne(x => x.ReplyToMessage).WithMany()
            .HasForeignKey(x => x.ReplyToMessageId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChatMessage>().HasOne(x => x.UserPlatform).WithMany()
            .HasForeignKey(x => x.UserPlatformId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChatMessage>().HasOne(x => x.OriginPlatform).WithMany()
            .HasForeignKey(x => x.OriginPlatformId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChatPlatform>().HasOne(x => x.Platform).WithMany()
            .HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserPlatform>().HasOne(x => x.Platform).WithMany()
            .HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MessagePlatform>().HasOne(x => x.ChatPlatform).WithMany()
            .HasForeignKey(x => x.ChatPlatformId).OnDelete(DeleteBehavior.Restrict);
    }
}
