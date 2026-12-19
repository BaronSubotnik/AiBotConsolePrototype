using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.Shared;

public sealed class BotMessageHandler : IMessageHandler
{
    private readonly IBotLogger? logger = null;
    private readonly ITelegramMessageSender sender;
    private readonly IAiProvider provider;


    public BotMessageHandler( ITelegramMessageSender sender, IAiProvider provider, IBotLogger? logger = null)
    {
        this.logger = logger;
        this.sender = sender;
        this.provider = provider;
    }

    
    public async Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        
        
        String responseFromAi = await provider.RequestForAi(new RequestForAi(update.BusinessMessage!.Text!, update.BusinessMessage!.Chat.Id, user:update.BusinessMessage.From), ct);
        
        await sender.SendTextMessageAsync(new TelegramTextMessage()
        {
            MessageText = responseFromAi,
            InChatId = update.BusinessMessage!.Chat.Id,
            BussinessId = update.BusinessMessage.BusinessConnectionId!,
            ParseMode = ParseMode.MarkdownV2,
            ReplyToMessageId = update.BusinessMessage.Id,
        }, ct);
    }
    public async Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
    {
        logger?.Log($"Ошибка {ex.InnerException} говорит: {ex.Message}");
    }
}
