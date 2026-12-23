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
                        var source = await db.ChatPlatforms.Include(x => x.Platform).SingleAsync(x => x.Platform.Code == incoming.Channel && x.ExternalChatId == incoming.ExternalChatId, stoppingToken);
                        var destinations = await db.ChatPlatforms.Include(x => x.Platform).Where(x => x.ChatId == source.ChatId && x.Id != source.Id && x.IsActive).ToListAsync(stoppingToken);

                        foreach (var destination in destinations)
                        {
                            var outgoing = new OutgoingChatMessage(messageId, destination.ExternalChatId, FormatText(incoming, source.Platform.Name));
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

    /// <summary>
    /// Добавляет к тексту имя отправителя и название исходной платформы
    /// </summary>
    /// <param name="incoming">Входящее сообщение</param>
    /// <param name="platformName">Название исходной платформы</param>
    /// <returns>Текст сообщения с именем отправителя и названием платформы</returns>
    private static string? FormatText(IncomingChatMessage incoming, string platformName)
    {
        if (string.IsNullOrWhiteSpace(incoming.Text))
        {
            return incoming.Text;
        }

        var sender = incoming.Sender;
        if (sender is null)
        {
            return $"Неизвестный отправитель пишет в {platformName}\n\n{incoming.Text}";
        }

        var name = string.Join(" ", new[] { sender.FirstName?.Trim(), sender.LastName?.Trim() }.Where(part => !string.IsNullOrWhiteSpace(part)));
        var username = sender.Username?.Trim().TrimStart('@');

        if (!string.IsNullOrWhiteSpace(username))
        {
            name = string.IsNullOrWhiteSpace(name) ? $"@{username}" : $"{name} (@{username})";
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            name = $"Пользователь {sender.ExternalUserId}";
        }

        return $"{name} пишет в {platformName}\n\n{incoming.Text}";
    }
}
