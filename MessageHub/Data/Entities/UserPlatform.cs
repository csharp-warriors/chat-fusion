namespace ChatFusion.MessageHub.Data;

/// <summary>
/// Учётная запись пользователя на платформе
/// </summary>
public sealed class UserPlatform
{
    /// <summary>
    /// Идентификатор учётной записи платформы
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Идентификатор пользователя в Identity после сопоставления учётной записи
    /// </summary>
    public Guid? UserId { get; set; }
    /// <summary>
    /// Идентификатор платформы
    /// </summary>
    public Guid PlatformId { get; set; }
    /// <summary>
    /// Платформа учётной записи
    /// </summary>
    public Platform Platform { get; set; } = null!;
    /// <summary>
    /// Идентификатор пользователя на платформе
    /// </summary>
    public string ExternalUserId { get; set; } = null!;
    /// <summary>
    /// Имя пользователя на платформе
    /// </summary>
    public string? Username { get; set; }
}
