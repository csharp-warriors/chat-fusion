using System.ComponentModel.DataAnnotations;

namespace ChatFusion.MessageHub.Worker.Options;

/// <summary>
/// Настройки потребителя сообщений Kafka
/// </summary>
public sealed class ConsumerOptions
{
    /// <summary>
    /// Наименование секции конфигурации
    /// </summary>
    public const string SectionName = "ConsumerOptions";
    /// <summary>
    /// Идентификатор группы потребителей Kafka
    /// </summary>
    [Required] public string GroupId { get; set; } = "message-hub";
}
