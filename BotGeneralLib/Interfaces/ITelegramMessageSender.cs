using BotGeneralLib.SharedDtos;
using Telegram.Bot;
namespace BotGeneralLib.Interfaces;

public interface ITelegramMessageSender
{
    Task SendTextMessageAsync(ITelegramTextMessage textMessage, CancellationToken cancellationToken = default);
    Task SendVoiceMessageAsync(ITelegramVoiceMessage voiceMessage, CancellationToken cancellationToken = default);
    Task SendMessageUniversalAsync(UnionTelegramMessage? message, CancellationToken cancellationToken = default);
    Task SendImageMessageAsync(ITelegramImageMessage imageMessage, CancellationToken cancellationToken = default);
}
