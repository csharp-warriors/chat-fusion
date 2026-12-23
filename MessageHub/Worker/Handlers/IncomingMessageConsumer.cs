using System.Text.Json;
using ChatFusion.MessageHub.Data;
using ChatFusion.MessageHub.Data.Handlers;
using ChatFusion.MessageHub.Worker.Options;
using ChatFusion.Shared.Models;
using ChatFusion.Shared.Options;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ChatFusion.MessageHub.Worker.Handlers;

/// <summary>
/// Сохраняет входящие сообщения и публикует их для активных получателей
/// </summary>
/// <param name="scopeFactory">Фабрика областей</param>
/// <param name="kafkaOptions">Настройки подключения к Kafka</param>
/// <param name="consumerOptions">Настройки группы потребителей</param>
/// <param name="logger">Журнал логирования</param>
public sealed class IncomingMessageConsumer(IServiceScopeFactory scopeFactory, IOptions<KafkaOptions> kafkaOptions, IOptions<ConsumerOptions> consumerOptions, ILogger<IncomingMessageConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Читает, сохраняет и публикует сообщения
    /// </summary>
    /// <param name="stoppingToken">Токен остановки службы</param>
    /// <returns>Задача работы потребителя</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = kafkaOptions.Value.BootstrapServers, GroupId = consumerOptions.Value.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest, EnableAutoCommit = false, EnableAutoOffsetStore = false
        };
        using var consumer = new ConsumerBuilder<string, string>(config).SetErrorHandler((_, error) => logger.LogError("Ошибка Kafka: {Error}", error.Reason)).Build();
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig {
            BootstrapServers = kafkaOptions.Value.BootstrapServers, EnableIdempotence = true, Acks = Acks.All, MessageTimeoutMs = 10000
        }).Build();

        consumer.Subscribe(kafkaOptions.Value.IncomingTopic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);
                var incoming = JsonSerializer.Deserialize<IncomingChatMessage>(result.Message.Value) ?? throw new InvalidDataException("Пустое сообщение Kafka");
                while (true)
                {
                    try
                    {
                        using var scope = scopeFactory.CreateScope();
                        var db = scope.ServiceProvider.GetRequiredService<HubDbContext>();
                        var messageId = await scope.ServiceProvider.GetRequiredService<IncomingMessageHandler>().HandleAsync(incoming, stoppingToken);
                        var source = await db.ChatPlatforms.SingleAsync(x => x.Platform.Code == incoming.Channel && x.ExternalChatId == incoming.ExternalChatId, stoppingToken);
                        var destinations = await db.ChatPlatforms.Include(x => x.Platform).Where(x => x.ChatId == source.ChatId && x.Id != source.Id && x.IsActive).ToListAsync(stoppingToken);

                        foreach (var destination in destinations)
                        {
                            var outgoing = new OutgoingChatMessage(messageId, destination.ExternalChatId, incoming.Text);
                            await producer.ProduceAsync($"chat.outgoing.{destination.Platform.Code}", new Message<string, string> { Key = destination.ExternalChatId, Value = JsonSerializer.Serialize(outgoing) }, stoppingToken);
                        }

                        consumer.Commit(result);
                        break;
                    }
                    catch (Exception ex) when (ex is DbUpdateException or Npgsql.NpgsqlException or KafkaException or TimeoutException)
                    {
                        logger.LogError(ex, "Ошибка сохранения или публикации сообщения, повтор через 5 секунд");
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                }

                logger.LogInformation("Обработано сообщение Kafka {TopicPartitionOffset}", result.TopicPartitionOffset);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) 
        { 
        }
        finally 
        { 
            consumer.Close(); 
        }
    }
}
