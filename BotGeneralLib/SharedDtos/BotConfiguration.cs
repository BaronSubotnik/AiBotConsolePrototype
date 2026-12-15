using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Polling;
namespace BotGeneralLib.SharedDtos;

public sealed record  BotConfiguration
{
    public required TelegramBotClient BotClient { get; init; }
    public required ReceiverOptions ReceiverOptions {get; init; }
    public required IMessageHandler MessageMaster {get; init; }

    public IBotLogger? Logger { get; init; } = null;

    public BotConfiguration()
    {
        
    }

    [SetsRequiredMembers]
    public BotConfiguration(IMessageHandler handler, TelegramBotClient botClient, ReceiverOptions receiverOptions, IBotLogger? logger = null)
    {
        BotClient = botClient;
        MessageMaster = handler;
        ReceiverOptions = receiverOptions;
        Logger = logger;
    }
}
