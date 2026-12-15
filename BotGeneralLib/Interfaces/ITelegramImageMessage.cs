namespace BotGeneralLib.Interfaces;

public interface ITelegramImageMessage : ITelegramMessage
{
    public String ImagePath { get; init; }
    public String? Description { get; init; } 
}
