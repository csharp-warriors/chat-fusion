using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatFusion.MaxAdapter.Api.Models.Max;

/// <summary>
/// Сообщение MAX
/// </summary>
public sealed class MaxMessage
{
    /// <summary>
    /// Отправитель сообщения
    /// </summary>
    [JsonPropertyName("sender")]
    public MaxUser? Sender { get; set; }

    /// <summary>
    /// Получатель сообщения
    /// </summary>
    [JsonPropertyName("recipient")]
    public MaxRecipient? Recipient { get; set; }

    /// <summary>
    /// Время отправки в миллисекундах Unix
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    /// <summary>
    /// Содержимое сообщения
    /// </summary>
    [JsonPropertyName("body")]
    public MaxMessageBody? Body { get; set; }

    /// <summary>
    /// Дополнительные поля сообщения
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

/// <summary>
/// Содержимое сообщения MAX
/// </summary>
public sealed class MaxMessageBody
{
    /// <summary>
    /// Идентификатор сообщения
    /// </summary>
    [JsonPropertyName("mid")]
    public string? Mid { get; set; }

    /// <summary>
    /// Текст сообщения
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Дополнительные поля содержимого сообщения
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
