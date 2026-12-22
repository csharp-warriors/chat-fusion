using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatFusion.MaxAdapter.Api.Models.Max;

/// <summary>
/// Пользователь MAX
/// </summary>
public sealed class MaxUser
{
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    [JsonPropertyName("user_id")]
    public long Id { get; set; }

    /// <summary>
    /// Признак бота
    /// </summary>
    [JsonPropertyName("is_bot")]
    public bool IsBot { get; set; }

    /// <summary>
    /// Имя пользователя
    /// </summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>
    /// Имя пользователя в MAX
    /// </summary>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    /// <summary>
    /// Дополнительные поля пользователя
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
