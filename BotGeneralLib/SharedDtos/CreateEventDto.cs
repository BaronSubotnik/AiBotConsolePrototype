using System.Diagnostics.CodeAnalysis;
using BotGeneralLib.Interfaces;
namespace BotGeneralLib.SharedDtos;

public readonly record struct CreateEventDto : IEventCreater
{
    public required String EventName { get; init; } //8
    public required String Description { get; init; }//8
    public required DateTime OccurentOn { get; init; }//8
    
    public String GetName() => EventName;
    public String GetDescription() => Description;
    public DateTime GetOccurenceOn() => OccurentOn;

    public CreateEventDto() {}

    [SetsRequiredMembers]
    public CreateEventDto(String eventName, String description, DateTime occurentOn)
    {
        EventName = eventName;
        Description = description;
        OccurentOn = occurentOn;
    }
}
