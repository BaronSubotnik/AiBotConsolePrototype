using System.Buffers;
using System.ComponentModel;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Others;
using BotGeneralLib.SharedDtos;
using Khonshu.Interfaces;
using Khonshu.ObamaGemini.ObamaAgentTools;
using Microsoft.Extensions.AI;
namespace AiBotConsolePrototype.Models;

public sealed class GenerateImageTool : IAgentTools
{
    private CloudFlareImageGeneration genTool;
    private ITelegramMessageSender sender;
    private IBotLogger? logger;
    
    public GenerateImageTool(String cloudFlareApiToken, String cloudFlareAccountId, ITelegramMessageSender sender, IBotLogger? logger = null)
    {
        this.sender = sender;
        this.logger = logger;
        genTool = new (cloudFlareApiKey: cloudFlareApiToken, cloudFlareAccountId: cloudFlareAccountId);
    }

    [Description("Генерирует картинку по запросу")]
    private async Task<String> GenerateAndSendImageMessageAsync(
        [Description("Правильный ChatId в который отправится картинка перепроверь!")]Int64 currentChatId,
        [Description("Запрос для генерации, всё распиши максимально детально чтоб получить очень качественный результат")]String prompt, 
        [Description("Количество steps по умолчанию 25 ставь на свой взгляд сколько надо")]UInt16 steps = 25, 
        [Description("Ширина картинки по умолчанию 1024")]UInt16 width = 1024, 
        [Description("Высота картинки по умолчанию 1024")]UInt16 height = 1024)
    {
        var genResult = await genTool.GenerateImageBase64Async(prompt, steps, width, height);
        if (genResult.IsError)
        {
            logger?.Log($"Не удалось сгенерить для чата {currentChatId} картинку {prompt}, error:{genResult.Base64OrErrorRawJson}");
            return "Ошибка генерации";
        }
        logger?.Log("Успешная картинка");
        return await SendBase64ImageAsync(currentChatId, genResult.Base64OrErrorRawJson.AsMemory());

    }

    private async Task<String> SendBase64ImageAsync(Int64 chatId, ReadOnlyMemory<Char> base64Chars)
    {
        ReadOnlySpan<Char> base64CharSpan = base64Chars.Span;
        if (base64CharSpan.IsEmpty)
        {
            logger?.Log("Ошибка, Картинка пустая");
            return "Ошибка, Картинка пустая";
        }
            

        if (String.IsNullOrEmpty(StaticValues.CurrentBusinessConnectionId))
        {
            String message = $"Не удалось отправить в чат {chatId} нет бизнес подключения";
            logger?.Log(message);
            return message;
        }
        
        Int32 byteCount = (base64CharSpan.Length / 4) * 3 + 3;
        
        Byte[] bytes = ArrayPool<Byte>.Shared.Rent(byteCount);
        try
        {
            if (!Convert.TryFromBase64Chars(base64CharSpan, bytes, out Int32 bytesWritten))
            {
                String message = $"Не удалось конвертировать картинку {chatId}";
                logger?.Log(message);
                return message;
            }
            
            ReadOnlyMemory<Byte> finalImageBytes = bytes.AsMemory(0, bytesWritten);
            await sender.SendImageMessageAsync(new TelegramImageBytesMessage()
            {
                BussinessId =  StaticValues.CurrentBusinessConnectionId,
                InChatId =  chatId,
                ImageBytes =  finalImageBytes,
            });
            
            logger?.Log("Успешно отправленно");
            return "Успешно сгенерированно и отправленно!";

        }
        finally
        {
            ArrayPool<Byte>.Shared.Return(bytes);
        }
    }

    public IEnumerable<AITool> GetTools() => [AIFunctionFactory.Create(GenerateAndSendImageMessageAsync)];
}
