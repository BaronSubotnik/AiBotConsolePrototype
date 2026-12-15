using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.SharedDtos;

public sealed record  TelegramTextMessage : ITelegramTextMessage
{
    public required String MessageText { get; init; }
    public Int32? ReplyToMessageId { get; init; } = null;
    public required Int64 InChatId { get; init; }
    public required String BussinessId { get; init; }
    public ParseMode ParseMode { get; init; } = ParseMode.None;

    
    
    [SetsRequiredMembers]
    public TelegramTextMessage(String message, Int64 inChatId, String bussinessId,Int32? replyToMessageId = null, ParseMode parseMode = ParseMode.None)
    {
        MessageText = message;
        ReplyToMessageId = replyToMessageId;
        InChatId = inChatId;
        BussinessId = bussinessId;
        ParseMode = parseMode;

    }

    public TelegramTextMessage() {}


}
