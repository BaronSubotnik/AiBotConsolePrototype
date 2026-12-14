namespace BotGeneralLib.Interfaces;

public interface IBotLogger
{
    void Log(ReadOnlySpan<Char> message);
}
