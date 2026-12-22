using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Telegram.Bot.Types;
namespace BotGeneralLib.SharedDtos;

[StructLayout(LayoutKind.Auto)]
public readonly record struct RequestForAi //32
{
    public required String RequestText { get; init; } = String.Empty; //8
    public User? User { get; init; } = null; //8
    public required Int64 ChatId { get; init; } = -1; //8

    public readonly List<ReadOnlyMemory<Byte>> DataBytesList { get; init; } = [];//8

 
    
    public RequestForAi(){}
    
    
    [SetsRequiredMembers]
    public RequestForAi(String requestText, Int64 chatId, List<ReadOnlyMemory<Byte>>? dataBytesList = null,User? user = null)
    {
        RequestText = requestText;
        User = user;
        ChatId = chatId;
        DataBytesList = dataBytesList ?? [];

    }

    public void AddDataItem(params ReadOnlyMemory<Byte>[] dataList)
    {
        DataBytesList.AddRange(dataList);
    }

    public void AddDataItem(List<ReadOnlyMemory<Byte>> dataList)
    {
        DataBytesList.AddRange(dataList);
    }

}
