using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
namespace BotGeneralLib.SharedDtos;

public sealed record TelegramVoiceMessage : ITelegramVoiceMessage
{
    public Int32? ReplyToMessageId { get; init; }
    public required Int64 InChatId { get; init; }
    public required String BussinessId { get; init; }
    public required String SoundPath { get; init; }
    public required String FileName { get; init; }
    
    [SetsRequiredMembers]
    public TelegramVoiceMessage(Int64 inChatId, String bussinessId, String soundPath, String fileName, Int32? replyToMessageId = null)
    {
        ReplyToMessageId = replyToMessageId;
        InChatId = inChatId;
        BussinessId = bussinessId;
        SoundPath = soundPath;
        FileName = fileName;
    }
    
    public  TelegramVoiceMessage()
    {
    }
    
}
