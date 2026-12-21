using BotGeneralLib.Interfaces;
using Khonshu.ObamaGemini;
namespace BotGeneralLib.Shared;

public sealed class MessageValidator
{
    private readonly IBotLogger? logger;
    private readonly ITelegramMessageSender sender;

    public MessageValidator(ITelegramMessageSender sender, IBotLogger? logger = null)
    {
        this.logger = logger;
        this.sender = sender;
    }

    public async Task<Boolean> ValidateTextMessageAsync(ITelegramTextMessage textMessage)
    {
        return true;
    }
}
