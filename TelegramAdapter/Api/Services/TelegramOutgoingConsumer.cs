using System.Net.Http.Json;
using System.Text.Json;
using ChatFusion.Shared.Consumers;
using ChatFusion.Shared.Models;
using ChatFusion.Shared.Options;
using Microsoft.Extensions.Options;

namespace ChatFusion.TelegramAdapter.Api.Services;

/// <summary>
/// Отправляет сообщения из Kafka через Telegram Bot API
/// </summary>
/// <param name="kafka">Настройки подключения к Kafka</param>
/// <param name="adapter">Настройки адаптера</param>
/// <param name="clients">Фабрика HTTP-клиентов</param>
/// <param name="logger">Журнал логирования</param>
public sealed class TelegramOutgoingConsumer(IOptions<KafkaOptions> kafka, IOptions<AdapterOptions> adapter, IHttpClientFactory clients, ILogger<TelegramOutgoingConsumer> logger) : OutgoingMessageConsumer(kafka, logger, TelegramService.Channel)
{
    /// <summary>
    /// Отправляет сообщение через Telegram Bot API
    /// </summary>
    /// <param name="message">Исходящее сообщение</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача отправки сообщения</returns>
    protected override async Task SendAsync(OutgoingChatMessage message, CancellationToken cancellationToken)
    {
        var options = adapter.Value;
        using var response = await clients.CreateClient("bot").PostAsJsonAsync($"{options.BaseUrl.TrimEnd('/')}/bot{options.Token}/sendMessage", new { chat_id = message.ExternalChatId, text = message.Text }, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        if (!body.RootElement.TryGetProperty("ok", out var ok) || ok.ValueKind != JsonValueKind.True)
        {
            throw new HttpRequestException("Telegram Bot API не подтвердил отправку сообщения");
        }
    }
}

