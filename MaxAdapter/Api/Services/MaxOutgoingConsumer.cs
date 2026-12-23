using System.Net.Http.Json;
using ChatFusion.Shared.Consumers;
using ChatFusion.Shared.Models;
using ChatFusion.Shared.Options;
using Microsoft.Extensions.Options;

namespace ChatFusion.MaxAdapter.Api.Services;

/// <summary>
/// Отправляет сообщения из Kafka через MAX Bot API
/// </summary>
/// <param name="kafka">Настройки подключения к Kafka</param>
/// <param name="adapter">Настройки адаптера</param>
/// <param name="clients">Фабрика HTTP-клиентов</param>
/// <param name="logger">Журнал логирования</param>
public sealed class MaxOutgoingConsumer(IOptions<KafkaOptions> kafka, IOptions<AdapterOptions> adapter, IHttpClientFactory clients, ILogger<MaxOutgoingConsumer> logger) : OutgoingMessageConsumer(kafka, logger, MaxService.Channel)
{
    /// <summary>
    /// Отправляет сообщение через MAX Bot API
    /// </summary>
    /// <param name="message">Исходящее сообщение</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача отправки сообщения</returns>
    protected override async Task SendAsync(OutgoingChatMessage message, CancellationToken cancellationToken)
    {
        var options = adapter.Value;
        var recipient = message.ExternalChatId.StartsWith("user:") ? $"user_id={Uri.EscapeDataString(message.ExternalChatId[5..])}" : $"chat_id={Uri.EscapeDataString(message.ExternalChatId)}";
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{options.BaseUrl.TrimEnd('/')}/messages?{recipient}");
        request.Headers.TryAddWithoutValidation("Authorization", options.Token);
        request.Content = JsonContent.Create(new { text = message.Text });
        using var response = await clients.CreateClient("bot").SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

