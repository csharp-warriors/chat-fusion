using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatFusion.MaxAdapter.Api.Models.Max;

/// <summary>
/// Получатель сообщения MAX
/// </summary>
public sealed class MaxRecipient
{
    /// <summary>
    /// Идентификатор чата
    /// </summary>
    [JsonPropertyName("chat_id")]
    public long? ChatId { get; set; }

    /// <summary>
    /// Тип чата
    /// </summary>
    [JsonPropertyName("chat_type")]
    public string? ChatType { get; set; }

    /// <summary>
    /// Идентификатор получателя в диалоге
    /// </summary>
    [JsonPropertyName("user_id")]
    public long? UserId { get; set; }

    /// <summary>
    /// Дополнительные поля получателя
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
