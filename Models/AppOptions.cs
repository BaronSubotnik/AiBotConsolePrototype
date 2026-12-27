namespace AiBotConsolePrototype.Models;

public sealed record AppOptions
{
    public required String TelegramToken { get; init; }
    public required String BotInstructions { get; init; }
    public required String CloudFlareApiKey { get; init; }
    public required String CloudFlareAccauntId { get; init; }
    public String? ExaSearchApiKey { get; init; }
}
