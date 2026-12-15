namespace BotGeneralLib.Interfaces;

public interface ITelegramVoiceMessage : ITelegramMessage
{
    String SoundPath { get; init; }
    String FileName { get; init; }
}
