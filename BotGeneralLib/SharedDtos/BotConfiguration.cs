using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Polling;
namespace BotGeneralLib.SharedDtos;

public sealed record  BotConfiguration
{
    public required TelegramBotClientOptions BotClientOptions { get; init; }
    public required ReceiverOptions ReceiverOptions {get; init; }
    public required IBotHandler MessageMaster {get; init; }

    public IBotLogger? Logger { get; init; } = null;

    public BotConfiguration()
    {
        
    }

    [SetsRequiredMembers]
    public BotConfiguration(IBotHandler handler, TelegramBotClientOptions botClientOptions, ReceiverOptions receiverOptions, IBotLogger? logger = null)
    {
        BotClientOptions = botClientOptions;
        MessageMaster = handler;
        ReceiverOptions = receiverOptions;
        Logger = logger;
    }
}
