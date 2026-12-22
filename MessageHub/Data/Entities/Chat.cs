namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Внутренний чат Message Hub
/// </summary>
public sealed class Chat
{
    /// <summary>
    /// Идентификатор чата
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Название чата
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Идентификатор владельца в Identity
    /// </summary>
    public Guid? OwnerUserId { get; set; }
    /// <summary>
    /// Время создания записи чата
    /// </summary>
    public DateTimeOffset Created { get; set; } = DateTimeOffset.UtcNow;
}
