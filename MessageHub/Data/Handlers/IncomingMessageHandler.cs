using ChatFusion.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFusion.MessageHub.Data.Handlers;

/// <summary>
/// Сохраняет входящие сообщения и связанные с ними записи платформы, чата и отправителя
/// </summary>
/// <param name="db">Контекст базы данных</param>
public sealed class IncomingMessageHandler(HubDbContext db)
{
    /// <summary>
    /// Сохраняет сообщение и возвращает его идентификатор
    /// </summary>
    /// <param name="incoming">Входящее сообщение из Kafka</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Идентификатор сохранённого сообщения</returns>
    /// <exception cref="InvalidDataException">Не заданы обязательные идентификаторы сообщения</exception>
    public async Task<Guid> HandleAsync(IncomingChatMessage incoming, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(incoming.Channel) || string.IsNullOrWhiteSpace(incoming.ExternalChatId) || string.IsNullOrWhiteSpace(incoming.ExternalMessageId) || (incoming.Sender is not null && string.IsNullOrWhiteSpace(incoming.Sender.ExternalUserId)))
        {
            throw new InvalidDataException("Сообщение не содержит обязательных идентификаторов");
        }

        var created = DateTimeOffset.FromUnixTimeMilliseconds(incoming.Timestamp);
        var platform = await db.Platforms.SingleOrDefaultAsync(x => x.Code == incoming.Channel, cancellationToken);
        if (platform is null)
        {
            platform = new Platform { Name = incoming.Channel, Code = incoming.Channel };
            db.Platforms.Add(platform);
        }

        var chatPlatform = await db.ChatPlatforms.Include(x => x.Chat).SingleOrDefaultAsync(x => x.PlatformId == platform.Id && x.ExternalChatId == incoming.ExternalChatId, cancellationToken);
        if (chatPlatform is null)
        {
            chatPlatform = new ChatPlatform { Platform = platform, ExternalChatId = incoming.ExternalChatId, Chat = new Chat() };
            db.ChatPlatforms.Add(chatPlatform);
        }
        else
        {
            var existing = await db.MessagePlatforms.Where(x => x.ChatPlatformId == chatPlatform.Id && x.ExternalMessageId == incoming.ExternalMessageId).Select(x => (Guid?)x.MessageId).SingleOrDefaultAsync(cancellationToken);
            if (existing.HasValue)
            {
                return existing.Value;
            }
        }

        UserPlatform? sender = null;
        if (incoming.Sender is not null)
        {
            sender = await db.UserPlatforms.SingleOrDefaultAsync(x => x.PlatformId == platform.Id && x.ExternalUserId == incoming.Sender.ExternalUserId, cancellationToken);
            if (sender is null)
            {
                sender = new UserPlatform { Platform = platform, ExternalUserId = incoming.Sender.ExternalUserId };
                db.UserPlatforms.Add(sender);
            }

            sender.Username = incoming.Sender.Username;
        }

        var message = new ChatMessage { Chat = chatPlatform.Chat, OriginPlatform = platform, UserPlatform = sender, Text = incoming.Text, Created = created };
        db.MessagePlatforms.Add(new MessagePlatform { Message = message, ChatPlatform = chatPlatform, ExternalMessageId = incoming.ExternalMessageId });
        await db.SaveChangesAsync(cancellationToken);
        return message.Id;
    }
}
