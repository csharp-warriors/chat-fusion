namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Платформа обмена сообщениями
/// </summary>
public sealed class Platform
{
    /// <summary>
    /// Идентификатор платформы
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Наименование платформы
    /// </summary>
    public string Name { get; set; } = null!;
    /// <summary>
    /// Уникальный код платформы, соответствующий каналу входящего сообщения
    /// </summary>
    public string Code { get; set; } = null!;
}
