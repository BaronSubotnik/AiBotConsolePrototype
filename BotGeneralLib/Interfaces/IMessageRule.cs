using BotGeneralLib.SharedDtos;
using Google.Protobuf;
namespace BotGeneralLib.Interfaces;

public interface IMessageRule
{
    public ValidationResult Validate(ReadOnlySpan<Char> textMessage);
}
