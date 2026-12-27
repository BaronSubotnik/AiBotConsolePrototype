using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization.Metadata;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared;
using EventJsonContext=BotGeneralLib.Others.EventJsonContext;
namespace BotGeneralLib.SharedDtos;

[StructLayout(LayoutKind.Auto)]
public readonly record struct EventInitial : IEventCreater, IJsonSerializeContext<EventInitial>//24
{
    public required String EventName { get; init; } //8
    public required String Description { get; init; } //8
    public required DateTime Date { get; init; } //8

    public EventInitial() {}

    [SetsRequiredMembers]
    public EventInitial(String eventName, String description, DateTime date)
    {
        EventName = eventName;
        Description = description;
        Date = date;
    }

    public String GetName() => EventName;
    public String GetDescription() => Description;
    public DateTime GetOccurenceOn() => Date;

    public static JsonTypeInfo<EventInitial> JsonTypeInfo => EventJsonContext.Default.EventInitial;
}
