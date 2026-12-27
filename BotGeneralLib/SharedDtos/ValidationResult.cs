using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BotGeneralLib.Shared.Enums;
namespace BotGeneralLib.SharedDtos;

[StructLayout(LayoutKind.Auto)]
public readonly record struct ValidationResult //12
{
    public  ValidationStatus Status { get; init; } = ValidationStatus.Ignored; //4
    public  UnionTelegramMessage? ReplyMessage { get; init; } = null; //8
    

    public ValidationResult(ValidationStatus status, UnionTelegramMessage? replyMessage = null)
    {
        Status = status;
        ReplyMessage = replyMessage;
        if (status == ValidationStatus.Processed && replyMessage is null)
            throw new ArgumentNullException(nameof(replyMessage));

    }
    
    public static ValidationResult Ignored() => new (ValidationStatus.Ignored);
    public static ValidationResult Processed(UnionTelegramMessage replyMessage) => new (ValidationStatus.Processed, replyMessage);
    public static ValidationResult NextSendToAi() => new (ValidationStatus.NextSendToAi);
}
