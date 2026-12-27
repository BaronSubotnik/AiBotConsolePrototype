using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
namespace BotGeneralLib.SharedDtos;

public sealed record TelegramImageBytesMessage : ITelegramBytesImageMessage
{
    public Int32? ReplyToMessageId { get; init; }
    public required Int64 InChatId { get; init; }
    public required String BussinessId { get; init; }
    public String? ImagePath {get; init; }
    public String? Description { get; init; }
    public required ReadOnlyMemory<Byte> ImageBytes { get; init; }
    

    [SetsRequiredMembers]
    public TelegramImageBytesMessage(Int64 inChatId, String bussinessId, ReadOnlyMemory<Byte> imageBytes, String? imagePath = null, Int32? replyToMessageId = null, String? description = null)
    {
        ReplyToMessageId = replyToMessageId;
        InChatId = inChatId;
        BussinessId = bussinessId;
        ImagePath = imagePath;
        Description = description;
        ImageBytes = imageBytes;
    }
    
    public  TelegramImageBytesMessage()
    {
    }
    
}
