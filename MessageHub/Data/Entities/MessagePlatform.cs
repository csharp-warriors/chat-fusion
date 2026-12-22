namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Представление сообщения в чате платформы
/// </summary>
public sealed class MessagePlatform
{
    /// <summary>
    /// Идентификатор внутреннего сообщения
    /// </summary>
    public Guid MessageId { get; set; }
    /// <summary>
    /// Внутреннее сообщение
    /// </summary>
    public ChatMessage Message { get; set; } = null!;
    /// <summary>
    /// Идентификатор связи чата с платформой
    /// </summary>
    public Guid ChatPlatformId { get; set; }
    /// <summary>
    /// Связь чата с платформой
    /// </summary>
    public ChatPlatform ChatPlatform { get; set; } = null!;
    /// <summary>
    /// Идентификатор сообщения в чате платформы
    /// </summary>
    public string ExternalMessageId { get; set; } = null!;
    /// <summary>
    /// Статус сообщения на платформе
    /// </summary>
    public string Status { get; set; } = "received";
    /// <summary>
    /// Количество попыток обработки
    /// </summary>
    public int Attempts { get; set; }
    /// <summary>
    /// Последняя ошибка обработки
    /// </summary>
    public string? LastError { get; set; }
}
