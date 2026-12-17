
using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Shared.Enums;
namespace BotGeneralLib.SharedDtos;

public readonly record struct MessageInTelegramChat
{
    public required String MessageText { get; init; }
    public required Role Role { get; init; }

    public MessageInTelegramChat() {}
    
    [SetsRequiredMembers]
    public MessageInTelegramChat(String messageText, Role role)
    {
        MessageText = messageText;
        Role = role;
    }
}
