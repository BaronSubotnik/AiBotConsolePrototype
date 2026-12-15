using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.Interfaces;

public interface ITelegramTextMessage : ITelegramMessage
{
    String MessageText { get; init; }
    ParseMode ParseMode { get; init; } 
}
