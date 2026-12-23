using System.Text.Json;
using ChatFusion.Shared.Models;
using ChatFusion.Shared.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChatFusion.Shared.Consumers;

/// <summary>
/// Читает исходящие сообщения платформы и подтверждает их после отправки
/// </summary>
/// <param name="kafkaOptions">Настройки подключения к Kafka</param>
/// <param name="logger">Журнал логирования</param>
/// <param name="channel">Наименование канала платформы</param>
public abstract class OutgoingMessageConsumer(IOptions<KafkaOptions> kafkaOptions, ILogger logger, string channel) : BackgroundService
{
    /// <summary>
    /// Отправляет сообщение через API платформы
    /// </summary>
    /// <param name="message">Исходящее сообщение</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача отправки сообщения</returns>
    protected abstract Task SendAsync(OutgoingChatMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Читает и отправляет сообщения платформы
    /// </summary>
    /// <param name="stoppingToken">Токен остановки службы</param>
    /// <returns>Задача работы потребителя</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = kafkaOptions.Value.BootstrapServers,
            GroupId = $"{channel}-adapter-outgoing", AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false, EnableAutoOffsetStore = false
        }).SetErrorHandler((_, error) => logger.LogError("Ошибка Kafka: {Error}", error.Reason)).Build();
        consumer.Subscribe($"chat.outgoing.{channel}");
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);
                var message = JsonSerializer.Deserialize<OutgoingChatMessage>(result.Message.Value) ?? throw new InvalidDataException("Пустое исходящее сообщение");
                if (string.IsNullOrWhiteSpace(message.ExternalChatId)) throw new InvalidDataException("Не указан чат получателя");
                if (string.IsNullOrWhiteSpace(message.Text))
                {
                    logger.LogWarning("Сообщение {MessageId} не содержит текста и не может быть отправлено", message.MessageId);
                }
                else
                {
                    while (true)
                    {
                        try
                        {
                            await SendAsync(message, stoppingToken);
                            break;
                        }
                        catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException or JsonException or IOException) && !stoppingToken.IsCancellationRequested)
                        {
                            logger.LogWarning("Не удалось отправить сообщение {MessageId}: {ErrorType}. Повтор через 5 секунд", message.MessageId, ex.GetType().Name);
                            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                        }
                    }
                }
                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        finally { consumer.Close(); }
    }
}

