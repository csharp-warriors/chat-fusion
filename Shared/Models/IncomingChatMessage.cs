using System.Text.Json.Serialization;

namespace ChatFusion.Shared.Models;

/// <summary>
/// Единый формат сообщения в топике chat.incoming
/// </summary>
public sealed record IncomingChatMessage(
    [property: JsonPropertyName("channel")] string Channel,
    [property: JsonPropertyName("externalChatId")] string ExternalChatId,
    [property: JsonPropertyName("externalMessageId")] string ExternalMessageId,
    [property: JsonPropertyName("chatType")] string? ChatType,
    [property: JsonPropertyName("sender")] IncomingChatSender? Sender,
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("timestamp")] long Timestamp);

/// <summary>
/// Отправитель входящего сообщения
/// </summary>
public sealed record IncomingChatSender(
    [property: JsonPropertyName("externalUserId")] string ExternalUserId,
    [property: JsonPropertyName("firstName")] string? FirstName,
    [property: JsonPropertyName("lastName")] string? LastName,
    [property: JsonPropertyName("username")] string? Username);
