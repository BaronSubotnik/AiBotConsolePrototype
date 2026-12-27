using System.Buffers;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using CommunityToolkit.HighPerformance;
using Telegram.Bot;
using Telegram.Bot.Types;
namespace BotGeneralLib.Shared;

public sealed class TelegramMessageSender : ITelegramMessageSender
{
    private IBotLogger? logger;
    private ITelegramBotClient bot;
    
    public TelegramMessageSender(ITelegramBotClient bot, IBotLogger? logger = null)
    {
        this.logger = logger;
        this.bot = bot;
    }


    public async Task SendTextMessageAsync(ITelegramTextMessage message, CancellationToken cancellationToken = default)
    {
        await bot.SendMessage(
            chatId: message.InChatId,
            text: message.MessageText,
            replyParameters: (message.ReplyToMessageId is {} id)? new ReplyParameters(){MessageId = id} : null,
            parseMode: message.ParseMode,
            businessConnectionId: message.BussinessId,
            cancellationToken: cancellationToken
            );
    }

    public async Task SendVoiceMessageAsync(ITelegramVoiceMessage voiceMessage, CancellationToken cancellationToken = default)
    {
        if(!File.Exists(voiceMessage.SoundPath))
            throw new FileNotFoundException("Файл не найден");
        
        await using var fs = new FileStream(voiceMessage.SoundPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0, useAsync: true);
        
        if(fs.Length is var fileLenght && fileLenght > Int32.MaxValue)
            throw new FileLoadException("Файл слишком большой");
        
        Int32 intFileLenght = (Int32)fileLenght;
        
        Byte[] voiceBytes = ArrayPool<Byte>.Shared.Rent(intFileLenght);
        try
        {
            Memory<Byte> soundBuffer = voiceBytes.AsMemory(0, intFileLenght);
            await fs.ReadExactlyAsync(soundBuffer, cancellationToken);
            
            await using var ms = new MemoryStream(voiceBytes, 0, intFileLenght, writable:false);
            
            await bot.SendVoice(
                chatId: voiceMessage.InChatId,
                voice: InputFile.FromStream(ms, voiceMessage.FileName), 
                businessConnectionId: voiceMessage.BussinessId,
                replyParameters: (voiceMessage.ReplyToMessageId is {} id) ? new ReplyParameters(){MessageId = id} : null,
                cancellationToken: cancellationToken
            );
        }
        finally
        {
            ArrayPool<Byte>.Shared.Return(voiceBytes, true);
        }
    }

    public async Task SendImageMessageAsync(ITelegramImageMessage imageMessage, CancellationToken cancellationToken = default)
    {
        if (imageMessage is ITelegramBytesImageMessage bytesImageMessage)
        {
            await SendImageBytesMessage(bytesImageMessage, cancellationToken);
            return;
        }
        
        if(!File.Exists(imageMessage.ImagePath))
            throw new FileNotFoundException("Файл не найден");
        
        
        await using var fs = new FileStream(imageMessage.ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0, useAsync: true);
        
        if(fs.Length is var fileLenght && fileLenght > Int32.MaxValue)
            throw new FileLoadException("Файл слишком большой");
        
        Int32 intFileLenght = (Int32)fileLenght;
        
        Byte[] imageBytes = ArrayPool<Byte>.Shared.Rent(intFileLenght);
        try
        {
            Memory<Byte> imageBuffer = imageBytes.AsMemory(0, intFileLenght);
            await fs.ReadExactlyAsync(imageBuffer, cancellationToken);
            
            await using var ms = new MemoryStream(imageBytes, 0, intFileLenght, writable:false);

            await bot.SendPhoto(
                chatId: imageMessage.InChatId,
                businessConnectionId: imageMessage.BussinessId,
                photo: InputFile.FromStream(ms),
                caption: imageMessage.Description,
                cancellationToken: cancellationToken
            );
        }
        finally
        {
            ArrayPool<Byte>.Shared.Return(imageBytes, true);
        }
    }

    public async Task SendImageMessageFromUriAsync(ITelegramImageMessage imageMessage, CancellationToken cancellationToken = default)
    {
        await bot.SendPhoto(
            chatId: imageMessage.InChatId,
            businessConnectionId: imageMessage.BussinessId,
            photo: InputFile.FromUri(imageMessage.ImagePath),
            caption: imageMessage.Description,
            cancellationToken: cancellationToken
        );
    }

    private async Task SendImageBytesMessage(ITelegramBytesImageMessage imageMessage, CancellationToken cancellationToken = default)
    {
        if(imageMessage.ImageBytes.Length is {} fileLenght && imageMessage.ImageBytes.IsEmpty)
            return;
        //
        // Byte[] imageBytes = ArrayPool<Byte>.Shared.Rent(imageMessage.ImageBytes.Length);
        // try
        // {
        //     imageMessage.ImageBytes.CopyTo(imageBytes);
        //     
        //     await using var ms = new MemoryStream(imageBytes, 0, fileLenght, writable:false);
        //     ms.Position = 0;
        //
        //     await bot.SendPhoto(
        //         chatId: imageMessage.InChatId,
        //         businessConnectionId: imageMessage.BussinessId,
        //         photo: InputFile.FromStream(ms),
        //         caption: imageMessage.Description,
        //         cancellationToken: cancellationToken
        //         );
        //
        //     
        // }
        // finally
        // {
        //     ArrayPool<Byte>.Shared.Return(imageBytes, true);
        // }
        
        await bot.SendPhoto(
            chatId: imageMessage.InChatId,
            businessConnectionId: imageMessage.BussinessId,
            photo: InputFile.FromStream(imageMessage.ImageBytes.AsStream()),
            caption: imageMessage.Description,
            cancellationToken: cancellationToken
            );
    }

    public async Task SendMessageUniversalAsync(UnionTelegramMessage? message, CancellationToken cancellationToken = default)
    {
        if (message is null)
            return;
            
        
        switch (message)
        {
            case TelegramTextMessage textMessage:
                await SendTextMessageAsync(textMessage, cancellationToken);
                break;
            
            case TelegramImageMessage imageMessage:
                await SendImageMessageAsync(imageMessage, cancellationToken);
                break;
            
            case TelegramVoiceMessage voiceMessage:
                await SendVoiceMessageAsync(voiceMessage, cancellationToken);
                break;
            
            
            default:
                return;
        }
    }
    
    
    
    
}
