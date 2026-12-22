namespace ChatFusion.Shared.Services;

/// <summary>
/// Результат обработки webhook-а
/// </summary>
public enum WebhookHandleResult
{
    /// <summary>
    /// Сообщение опубликовано
    /// </summary>
    Published,
    /// <summary>
    /// В событии нет нового сообщения
    /// </summary>
    NoMessage,
    /// <summary>
    /// Сообщение отправлено ботом
    /// </summary>
    SkippedBot,
    /// <summary>
    /// Сообщение уже обрабатывалось
    /// </summary>
    Duplicate
}

