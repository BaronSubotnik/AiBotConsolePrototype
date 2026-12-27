using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Shared.ValidateRules;

public sealed class WordRule : IMessageRule
{
    
    public ValidationResult Validate(ReadOnlySpan<Char> textMessage)
    {

        return ValidationResult.NextSendToAi();
    }
}
