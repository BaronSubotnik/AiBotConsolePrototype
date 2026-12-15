using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
namespace BotGeneralLib.SharedDtos;

public sealed record TelegramImageMessage : ITelegramImageMessage
{

    public Int32? ReplyToMessageId { get; init; }
    public required Int64 InChatId { get; init; }
    public required String BussinessId { get; init; }
    public required String ImagePath { get; init; }
    public String? Description { get; init; }
    

    [SetsRequiredMembers]
    public TelegramImageMessage(Int64 inChatId, String bussinessId, String imagePath, Int32? replyToMessageId = null, String? description = null)
    {
        ReplyToMessageId = replyToMessageId;
        InChatId = inChatId;
        BussinessId = bussinessId;
        ImagePath = imagePath;
        Description = description;
    }
    
    public  TelegramImageMessage()
    {
    }
}
