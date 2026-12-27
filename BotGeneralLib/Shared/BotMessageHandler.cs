using BotGeneralLib.Interfaces;
using BotGeneralLib.Others;
using BotGeneralLib.Shared.Enums;
using BotGeneralLib.SharedDtos;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;


namespace BotGeneralLib.Shared;

public sealed class BotMessageHandler : IMessageHandler
{
    private readonly IBotLogger? logger;
    private readonly ITelegramMessageSender sender;
    private readonly AiMessageBatcher batcher;
    private readonly MessageValidator validator;


    public BotMessageHandler(ITelegramMessageSender sender, AiMessageBatcher batcher, MessageValidator validator, IBotLogger? logger = null)
    {
        this.logger = logger;
        this.sender = sender;
        this.batcher = batcher;
        this.validator = validator;
    }

    
    public async Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        if(update.BusinessMessage is not {} currentMessage)
            return;
        
        if(currentMessage.BusinessConnectionId is not {} businessId)
            return;
        
        if(currentMessage.Type == MessageType.Sticker)
            return;

        StaticValues.CurrentBusinessConnectionId = businessId;
        
        String messageText = $"{currentMessage.Text} {currentMessage.Caption}";
        var user =  currentMessage.From;
        
        var validResult = validator.ValidateAllRules(messageText.Length <= 2 ? "Изображение".AsSpan() : messageText.AsSpan());

        switch (validResult.Status)
        {
            case ValidationStatus.Ignored:
                logger?.Log($"Сообщение {messageText}, {user?.Username} {user?.FirstName} проигнорировано");
                return;
            
            case ValidationStatus.Processed:
                await sender.SendMessageUniversalAsync(validResult.ReplyMessage, cancellationToken: ct);
                return;
            
            case ValidationStatus.NextSendToAi:
                break;
            
            default:
                logger?.Log($"Дефолт {messageText}, {user?.Username} {user?.FirstName} проигнорировано");
                return;
        }
        
        Int64 currentChatId = currentMessage.Chat.Id;

        await batcher.CreateOrAddMessageAsync(currentChatId, businessId, await CreateRequestAsync(bot, currentMessage, messageText, ct), ct);
        
    }
    public Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
    {
        logger?.Log($"Ошибка {ex.InnerException} говорит: {ex.Message}");
        return Task.CompletedTask;
    }

    private async Task<RequestForAi> CreateRequestAsync(ITelegramBotClient bot, Message message, String messageText, CancellationToken ct)
    {
        Int64 currentChatId = message.Chat.Id;
        User? userFrom = message.From;


        if (message.Photo is not { Length: > 0 } images)
        {
            return new RequestForAi()
            {
                ChatId = currentChatId,
                RequestText = messageText,
                User = userFrom,
            };
        }
        var photo = images.FirstOrDefault(f => Math.Max(f.Width, f.Height) >= 800) ?? images[^1];

        if (!(photo.FileSize < Int32.MaxValue))
        {
            return new RequestForAi()
            {
                ChatId = currentChatId,
                RequestText = messageText,
                User = userFrom,
            };
        }
            
        Int32 fileSize = (Int32)photo.FileSize;

        Byte[] imageBytes = new Byte[fileSize];
        await using var ms = new MemoryStream(imageBytes, 0, fileSize, true);
                    
        await bot.GetInfoAndDownloadFile(photo.FileId, ms, ct);
                    
        ReadOnlyMemory<Byte> memoryImageBytes = imageBytes.AsMemory(0, fileSize);

        return new RequestForAi()
        {
            ChatId = currentChatId,
            RequestText = messageText.Length <= 2? "Опиши изображение" : messageText,
            User = userFrom,
            DataBytesList = [memoryImageBytes]
        };

    }
}
