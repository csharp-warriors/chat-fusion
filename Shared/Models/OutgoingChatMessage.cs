using System.Text.Json.Serialization;

namespace ChatFusion.Shared.Models;

/// <summary>
/// Сообщение для отправки в чат платформы
/// </summary>
/// <param name="MessageId">Идентификатор входящего сообщения</param>
/// <param name="ExternalChatId">Идентификатор чата получателя на платформе</param>
/// <param name="Text">Текст сообщения</param>
public sealed record OutgoingChatMessage(
    [property: JsonPropertyName("messageId")] Guid MessageId,
    [property: JsonPropertyName("externalChatId")] string ExternalChatId,
    [property: JsonPropertyName("text")] string? Text);
