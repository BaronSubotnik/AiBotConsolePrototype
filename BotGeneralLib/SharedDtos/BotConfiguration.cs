using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BotGeneralLib.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Polling;
namespace BotGeneralLib.SharedDtos;

[StructLayout(LayoutKind.Auto)]
public readonly record struct BotConfiguration //32
{
    public required TelegramBotClient BotClient { get; init; } //8
    public required ReceiverOptions ReceiverOptions {get; init; }//8
    public required IMessageHandler MessageMaster {get; init; }//8

    public IBotLogger? Logger { get; init; } = null;//8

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
