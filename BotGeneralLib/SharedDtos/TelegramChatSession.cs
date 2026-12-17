using System.Diagnostics.CodeAnalysis;
namespace BotGeneralLib.SharedDtos;

public sealed class TelegramChatSession
{
    public required List<MessageInTelegramChat> Messages { get; set; } = [];
    public required Boolean IsMuted {get; set;} = false;
    
    public TelegramChatSession() {}

    [SetsRequiredMembers]
    public TelegramChatSession(List<MessageInTelegramChat> messages,Boolean isMuted) {
        IsMuted = isMuted;
        this.Messages = messages;
    }
}
