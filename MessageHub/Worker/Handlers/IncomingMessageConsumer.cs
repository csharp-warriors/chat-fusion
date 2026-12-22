using System.Text.Json;
using ChatFusion.MessageHub.Data.Handlers;
using ChatFusion.MessageHub.Worker.Options;
using ChatFusion.Shared.Models;
using ChatFusion.Shared.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace ChatFusion.MessageHub.Worker.Handlers;

/// <summary>
/// Читает входящие сообщения
/// </summary>
/// <param name="scopeFactory">Фабрика областей</param>
/// <param name="kafkaOptions">Настройки подключения</param>
/// <param name="consumerOptions">Настройки группы потребителей</param>
/// <param name="logger">Журнал логирования</param>
public sealed class IncomingMessageConsumer(IServiceScopeFactory scopeFactory, IOptions<KafkaOptions> kafkaOptions, IOptions<ConsumerOptions> consumerOptions, ILogger<IncomingMessageConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Читает и сохраняет сообщения
    /// </summary>
    /// <param name="stoppingToken">Токен остановки службы</param>
    /// <returns>Задача работы потребителя</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = kafkaOptions.Value.BootstrapServers,
            GroupId = consumerOptions.Value.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).SetErrorHandler((_, error) => logger.LogError("Ошибка Kafka: {Error}", error.Reason)).Build();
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
                        await scope.ServiceProvider.GetRequiredService<IncomingMessageHandler>().HandleAsync(incoming, stoppingToken);
                        break;
                    }
                    catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
                    {
                        logger.LogError(ex, "Ошибка записи в PostgreSQL, повтор через 5 секунд");
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                }
                consumer.Commit(result);
                logger.LogInformation("Сохранено сообщение Kafka {TopicPartitionOffset}", result.TopicPartitionOffset);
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
