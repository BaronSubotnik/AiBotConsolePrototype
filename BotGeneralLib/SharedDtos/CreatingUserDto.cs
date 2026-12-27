using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Telegram.Bot.Types;
namespace BotGeneralLib.SharedDtos;

[StructLayout(LayoutKind.Auto)]
public readonly record struct CreatingUserDto // 16
{
    public required Int64 ChatId { get; init; } = -1; //8
    public required User? User { get; init; } = null; //8

    public CreatingUserDto() {}

    [SetsRequiredMembers]
    public CreatingUserDto(Int64 chatId, User? user = null)
    {
        ChatId = chatId;
        User = user;
    }
}
