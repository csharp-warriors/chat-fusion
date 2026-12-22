namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Связь внутреннего чата с чатом на платформе
/// </summary>
public sealed class ChatPlatform
{
    /// <summary>
    /// Идентификатор связи
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Идентификатор внутреннего чата
    /// </summary>
    public Guid ChatId { get; set; }
    /// <summary>
    /// Внутренний чат
    /// </summary>
    public Chat Chat { get; set; } = null!;
    /// <summary>
    /// Идентификатор платформы
    /// </summary>
    public Guid PlatformId { get; set; }
    /// <summary>
    /// Платформа чата
    /// </summary>
    public Platform Platform { get; set; } = null!;
    /// <summary>
    /// Идентификатор чата на платформе
    /// </summary>
    public string ExternalChatId { get; set; } = null!;
    /// <summary>
    /// Признак активной связи с платформой
    /// </summary>
    public bool IsActive { get; set; } = true;
}
