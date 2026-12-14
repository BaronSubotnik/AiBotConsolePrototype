using BotGeneralLib.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
namespace BotGeneralLib.Shared;

public sealed class BotMessageHandler : IBotHandler
{

    public async Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct) => throw new NotImplementedException();
    public async Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct) => throw new NotImplementedException();
}
