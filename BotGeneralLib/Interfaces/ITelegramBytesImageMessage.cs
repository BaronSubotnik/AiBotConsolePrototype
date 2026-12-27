namespace BotGeneralLib.Interfaces;

public interface ITelegramBytesImageMessage : ITelegramImageMessage
{
    public ReadOnlyMemory<Byte> ImageBytes { get; init; }
}
