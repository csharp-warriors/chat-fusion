using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatFusion.MaxAdapter.Api.Models.Max;

/// <summary>
/// Событие MAX Bot API
/// </summary>
public sealed class MaxUpdate
{
    /// <summary>
    /// Тип события
    /// </summary>
    [JsonPropertyName("update_type")]
    public string? UpdateType { get; set; }

    /// <summary>
    /// Время события в миллисекундах Unix
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    /// <summary>
    /// Новое сообщение
    /// </summary>
    [JsonPropertyName("message")]
    public MaxMessage? Message { get; set; }

    /// <summary>
    /// Дополнительные поля события
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
