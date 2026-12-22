namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Сообщение внутреннего чата
/// </summary>
public sealed class ChatMessage
{
    /// <summary>
    /// Идентификатор сообщения
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Идентификатор чата
    /// </summary>
    public Guid ChatId { get; set; }
    /// <summary>
    /// Чат сообщения
    /// </summary>
    public Chat Chat { get; set; } = null!;
    /// <summary>
    /// Идентификатор учётной записи отправителя на платформе
    /// </summary>
    public Guid? UserPlatformId { get; set; }
    /// <summary>
    /// Учётная запись отправителя на платформе
    /// </summary>
    public UserPlatform? UserPlatform { get; set; }
    /// <summary>
    /// Идентификатор платформы, на которой создано сообщение
    /// </summary>
    public Guid OriginPlatformId { get; set; }
    /// <summary>
    /// Платформа, на которой создано сообщение
    /// </summary>
    public Platform OriginPlatform { get; set; } = null!;
    /// <summary>
    /// Текст сообщения
    /// </summary>
    public string? Text { get; set; }
    /// <summary>
    /// Идентификатор сообщения, на которое дан ответ
    /// </summary>
    public Guid? ReplyToMessageId { get; set; }
    /// <summary>
    /// Сообщение, на которое дан ответ
    /// </summary>
    public ChatMessage? ReplyToMessage { get; set; }
    /// <summary>
    /// Время создания сообщения на исходной платформе
    /// </summary>
    public DateTimeOffset Created { get; set; }
    /// <summary>
    /// Время изменения сообщения
    /// </summary>
    public DateTimeOffset? Updated { get; set; }
    /// <summary>
    /// Время удаления сообщения
    /// </summary>
    public DateTimeOffset? Deleted { get; set; }
}
