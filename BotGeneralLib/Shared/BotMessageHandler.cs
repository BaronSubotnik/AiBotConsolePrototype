using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Telegram.Bot;
using Telegram.Bot.Types;
namespace BotGeneralLib.Shared;

public sealed class BotMessageHandler : IMessageHandler
{
    private IBotLogger? logger = null;
    private ITelegramMessageSender sender;

    public BotMessageHandler(IBotLogger? logger, ITelegramMessageSender sender)
    {
        this.logger = logger;
        this.sender = sender;
    }



    public async Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        await sender.SendTextMessageAsync(new TelegramTextMessage()
        {
            MessageText = "Venom",
            InChatId = update.BusinessMessage!.Chat.Id,
            BussinessId = update.BusinessMessage.BusinessConnectionId!
        }, ct);
    }
    public async Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
    {
        logger?.Log($"Ошибка {ex.InnerException} говорит: {ex.Message}");
    }
}
