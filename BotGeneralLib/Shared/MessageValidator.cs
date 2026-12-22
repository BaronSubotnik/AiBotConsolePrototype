using System.Runtime.InteropServices;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared.Enums;
using BotGeneralLib.SharedDtos;
using Google.Protobuf;
using Khonshu.ObamaGemini;
namespace BotGeneralLib.Shared;

public sealed class MessageValidator
{
    private readonly IReadOnlyList<IMessageRule>? rules = null;
    private readonly IBotLogger? logger = null;

    public MessageValidator(IEnumerable<IMessageRule> rules, IBotLogger? logger = null)
    {
        this.rules = rules as IReadOnlyList<IMessageRule> ?? rules.ToList();
        this.logger = logger;
    }

    public ValidationResult ValidateAllRules(ReadOnlySpan<Char> message)
    {
        if (rules is null)
        {
            logger?.Log("Нет правил они null");
            return ValidationResult.Ignored();
        }


        if (rules.Count == 0 || message.IsEmpty)
        {
            logger?.Log($"Либо правил 0 либо сообщение пустое {message.IsEmpty} {message}");
            return ValidationResult.Ignored();
        }
            

        for (Int32 i = 0; i < rules.Count; i++)
        {
            var ruleResult =  rules[i].Validate(message);

            if (ruleResult.Status != ValidationStatus.NextSendToAi) 
                return ruleResult;
        }

        return ValidationResult.NextSendToAi();

    }

    public static ValidationResult Validate(ReadOnlySpan<Char> message, List<IMessageRule> rules)
    {
        if (rules.Count == 0 || message.IsEmpty)
            return ValidationResult.Ignored();

        foreach (ref readonly var i in CollectionsMarshal.AsSpan(rules))
        {
            var ruleResult = i.Validate(message);
            
            if (ruleResult.Status != ValidationStatus.NextSendToAi)
                return ruleResult;
        }
        
        return ValidationResult.NextSendToAi();
    }


}