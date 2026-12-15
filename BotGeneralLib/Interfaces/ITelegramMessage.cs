using Telegram.Bot;
using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.Interfaces;

public interface ITelegramMessage
{
    Int32? ReplyToMessageId { get; init; }
    Int64 InChatId { get; init; }
    String BussinessId { get; init; }
}
