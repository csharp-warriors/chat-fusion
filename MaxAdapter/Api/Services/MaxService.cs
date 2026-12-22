using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using ChatFusion.MaxAdapter.Api.Models.Max;
using ChatFusion.MaxAdapter.Api.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace ChatFusion.MaxAdapter.Api.Services;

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

/// <summary>
/// Сервис обработки сообщений MAX
/// </summary>
public sealed class MaxService(IConnectionMultiplexer redis, IProducer<string, string> producer, IOptions<KafkaOptions> kafkaOptions, ILogger<MaxService> logger)
{
    /// <summary>
    /// Опции сериализации JSON
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };
    /// <summary>
    /// Срок хранения метки дедупликации
    /// </summary>
    private static readonly TimeSpan DeduplicationTtl = TimeSpan.FromHours(24);
    /// <summary>
    /// Наименование канала
    /// </summary>
    public const string Channel = "max";

    /// <summary>
    /// Публикует новое сообщение MAX в Kafka
    /// </summary>
    /// <param name="update">Событие MAX</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Результат обработки события</returns>
    public async Task<WebhookHandleResult> HandleAsync(MaxUpdate update, CancellationToken cancellationToken)
    {
        if (update.UpdateType != "message_created" || update.Message is null)
        {
            logger.LogInformation("Событие MAX {UpdateType} не содержит нового сообщения", update.UpdateType);
            return WebhookHandleResult.NoMessage;
        }

        var message = update.Message;
        if (message.Sender?.IsBot == true)
        {
            logger.LogInformation("Сообщение MAX от бота {BotId} пропущено", message.Sender.Id);
            return WebhookHandleResult.SkippedBot;
        }

        var chatId = message.Recipient?.ChatId?.ToString(CultureInfo.InvariantCulture)
            ?? (message.Recipient?.ChatType == "dialog" && message.Sender is not null
                ? $"user:{message.Sender.Id.ToString(CultureInfo.InvariantCulture)}"
                : null);
        var messageId = message.Body?.Mid;
        if (chatId is null || string.IsNullOrWhiteSpace(messageId))
        {
            throw new InvalidDataException("В сообщении MAX отсутствует идентификатор чата или сообщения");
        }

        using var scope = logger.BeginScope(new Dictionary<string, object>
        {
            ["ExternalChatId"] = chatId,
            ["ExternalMessageId"] = messageId,
        });

        var deduplicationKey = $"dedup:{Channel}:{chatId}:{messageId}";
        if (await redis.GetDatabase().KeyExistsAsync(deduplicationKey))
        {
            logger.LogInformation("Сообщение {ExternalChatId:l}:{ExternalMessageId:l} уже обработано", chatId, messageId);
            return WebhookHandleResult.Duplicate;
        }

        var kafkaMessage = new Message<string, string>
        {
            Key = $"{Channel}:{chatId}",
            Value = JsonSerializer.Serialize(update, JsonOptions),
            Headers = new Headers { { "source", Encoding.UTF8.GetBytes(Channel) } }
        };

        var result = await producer.ProduceAsync(kafkaOptions.Value.IncomingTopic, kafkaMessage, cancellationToken);
        logger.LogInformation("Сообщение {ExternalChatId:l}:{ExternalMessageId:l} опубликовано в {Topic:l} (partition {Partition}, offset {Offset})", chatId, messageId, result.Topic, result.Partition.Value, result.Offset.Value);
        await redis.GetDatabase().StringSetAsync(deduplicationKey, DateTimeOffset.UtcNow.ToString("O"), DeduplicationTtl);
        return WebhookHandleResult.Published;
    }
}
