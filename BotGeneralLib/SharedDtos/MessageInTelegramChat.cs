
using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Shared.Enums;
namespace BotGeneralLib.SharedDtos;

public readonly record struct MessageInTelegramChat // 16
{
    public required String MessageText { get; init; } // 8
    public required MessageRole MessageRole { get; init; } //4
    

    public MessageInTelegramChat() {}
    
    [SetsRequiredMembers]
    public MessageInTelegramChat(String messageText, MessageRole messageRole)
    {
        MessageText = messageText;
        MessageRole = messageRole;
    }
}
