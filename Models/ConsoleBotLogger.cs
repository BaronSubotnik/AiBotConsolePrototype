using BotGeneralLib.Interfaces;
namespace AiBotConsolePrototype.Models;

public sealed class ConsoleBotLogger : IBotLogger
{

    public void Log(ReadOnlySpan<Char> message)
    {
        Console.WriteLine(message);
    }
}
