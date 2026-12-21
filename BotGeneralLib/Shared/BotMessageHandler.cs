using System.Buffers;
using System.Numerics.Tensors;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Org.BouncyCastle.Crypto.Paddings;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.Shared;

public sealed class BotMessageHandler : IMessageHandler
{
    private readonly IBotLogger? logger = null;
    private readonly ITelegramMessageSender sender;
    private readonly IAiProvider provider;
    private readonly AiMessageBatcher batcher;


    public BotMessageHandler(ITelegramMessageSender sender, IAiProvider provider, AiMessageBatcher batcher, IBotLogger? logger = null)
    {
        this.logger = logger;
        this.sender = sender;
        this.provider = provider;
        this.batcher = batcher;
    }

    
    public async Task MessageHandlerAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        if(update.BusinessMessage is not {} currentMessage)
            return;
        
        if(currentMessage.BusinessConnectionId is not {} businessId)
            return;

        String messageText = $"{currentMessage.Text} {currentMessage.Caption}";
        
        Int64 currentChatId = currentMessage.Chat.Id;
        User? userFrom = currentMessage.From;
        ;

        // Boolean isRentArray = false;

        Byte[]? imageBytes = null;

        try
        {

            RequestForAi? request = null;
            if (currentMessage.Photo is { Length: > 0 } images)
            {
                var photo = images.FirstOrDefault(f => Math.Max(f.Width, f.Height) >= 800) ?? images[^1];

                if (photo.FileSize < Int32.MaxValue)
                {
                    Int32 fileSize = (Int32)photo.FileSize;
                    // isRentArray = true;
                    
                    // imageBytes = ArrayPool<Byte>.Shared.Rent(fileSize);
                    imageBytes = new Byte[fileSize];
                    await using var ms = new MemoryStream(imageBytes, 0, fileSize, true);
                    
                    await bot.GetInfoAndDownloadFile(photo.FileId, ms, ct);
                    
                    ReadOnlyMemory<Byte> memoryImageBytes = imageBytes.AsMemory(0, fileSize);

                    request = new RequestForAi()
                    {
                        ChatId = currentChatId,
                        RequestText = messageText.Length <= 2? "Опиши изображение" : messageText,
                        User = userFrom,
                        DataBytesList = [memoryImageBytes]
                    };
                }


            }
        
            await batcher.CreateOrAddMessageAsync(currentChatId, businessId,request ??  new RequestForAi()
            {
                ChatId = currentChatId,
                RequestText =  messageText,
                User = userFrom,
            }, ct);
        

        }
        finally
        {
            // if(isRentArray && imageBytes is not null)
            //     ArrayPool<Byte>.Shared.Return(imageBytes!);
        }
        
    }
    public async Task ErrorHandlerAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
    {
        logger?.Log($"Ошибка {ex.InnerException} говорит: {ex.Message}");
    }
}
