using Telegram.Bot;
using Telegram.Bot.Types;
namespace BotGeneralLib.Interfaces;

public interface IBotHandler
{
    Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct);
    Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct);
}
