using ChatFusion.MaxAdapter.Api.Models.Max;
using ChatFusion.MaxAdapter.Api.Options;
using ChatFusion.MaxAdapter.Api.Services;
using Confluent.Kafka;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text;

namespace ChatFusion.MaxAdapter.Api.Controllers;

/// <summary>
/// Прием обновлений от MAX Bot API
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class MaxController(MaxService service, IOptionsMonitor<AdapterOptions> adapterOptions, IOptions<KafkaOptions> kafkaOptions, ILogger<MaxController> logger) : ControllerBase
{
    #region Constants

    /// <summary>
    /// Наименование заголовка с секретом webhook-а
    /// </summary>
    public const string SecretTokenHeader = "X-Max-Bot-Api-Secret";

    #endregion

    #region Actions

    /// <summary>
    /// Webhook для получения сообщений из MAX
    /// </summary>
    /// <param name="update">Обновление MAX</param>
    /// <param name="secretToken">Секрет</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Результат</returns>
    [HttpPost("webhook")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Webhook([FromBody] MaxUpdate update, [FromHeader(Name = SecretTokenHeader)] string? secretToken, CancellationToken cancellationToken)
    {
        logger.LogInformation("Получено событие MAX {UpdateType}", update.UpdateType);

        if (adapterOptions.CurrentValue.WebhookSecret != secretToken)
        {
            logger.LogWarning("Событие {UpdateType} отклонено: неверный секрет webhook-а", update.UpdateType);
            return Unauthorized();
        }

        var result = await service.HandleAsync(update, cancellationToken);
        logger.LogInformation("Событие {UpdateType} обработано с результатом {Result}", update.UpdateType, result);
        return Ok();
    }

    /// <summary>
    /// Выводит последнее сообщение из Kafka
    /// </summary>
    [HttpGet("kafka/latest")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetLatestKafkaMessage()
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = kafkaOptions.Value.BootstrapServers,
            GroupId = $"max-debug-{Guid.NewGuid():N}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true,
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(kafkaOptions.Value.IncomingTopic);

        try
        {
            var latest = consumer.Consume(TimeSpan.FromMilliseconds(1000));
            while (latest is not null)
            {
                var next = consumer.Consume(TimeSpan.Zero);
                if (next is null)
                {
                    break;
                }

                latest = next;
            }

            if (latest is null)
            {
                return NoContent();
            }

            return Ok(new
            {
                latest.Message.Key,
                latest.Message.Value,
                Headers = latest.Message.Headers.ToDictionary(
                    header => header.Key,
                    header => Encoding.UTF8.GetString(header.GetValueBytes())),
                latest.Topic,
                Partition = latest.Partition.Value,
                Offset = latest.Offset.Value,
            });
        }
        finally
        {
            consumer.Close();
        }
    }

    #endregion
}
