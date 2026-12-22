using System.ComponentModel;
using System.Globalization;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Khonshu.Interfaces;
using Microsoft.Extensions.AI;
namespace AiBotConsolePrototype.Models;

public sealed class AgentTools : IAgentTools
{
    
    private readonly IEventProvider  eventProvider;
    private readonly IBotLogger? logger = null;
    public AgentTools(IEventProvider eventProvider, IBotLogger? logger = null)
    {
        this.eventProvider = eventProvider;
        this.logger = logger;
    }
    

    public IEnumerable<AITool> GetTools()
    {
        return [
            AIFunctionFactory.Create(GetNowTimeAndDate),
            AIFunctionFactory.Create(CreateEvent),
            AIFunctionFactory.Create(CreateEvent),
        ];
    }

    [Description("Используй, если нужно узнать текущую дату, время и день недели")]
    public String GetNowTimeAndDate()
    {
        var now = DateTime.Now;
        return $"{now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)} ({now.DayOfWeek})";
    }

    [Description("Используй чтоб создать событие записать назначить")]
    public async Task<String> CreateEvent
        (
        [Description("Название события")] String eventName,
        [Description("Краткое описание события, важные или ключевые моменты")] String eventDescription,
        [Description("Дата и время события строго в формате ISO 8601: YYYY-MM-DDTHH:mm:ss.")]String dateTimeEvent
        )
    {
        if (!DateTime.TryParse(dateTimeEvent, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTime))
            return "Ошибка парсинга! проверь дату и время! Передай dateTimeEvent строго в формате YYYY-MM-DDTHH:mm:ss (например: 2026-12-25T15:30:00).";

        String result = await eventProvider.CreateEventAsync(new EventInitial()
        {
            EventName = eventName,
            Description = eventDescription,
            Date = dateTime
        });
        
        return result;
    }
    
    [Description("Используй чтоб получить данные о всех назначеных событиях")]
    public async Task<String> GetAllEvents()
    {
        return await eventProvider.GetAllEventsAsync();
    }
}
