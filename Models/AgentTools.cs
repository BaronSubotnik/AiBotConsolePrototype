using System.ComponentModel;
using System.Globalization;
using Khonshu.Interfaces;
using Microsoft.Extensions.AI;
namespace AiBotConsolePrototype.Models;

public sealed class AgentTools : IAgentTools
{

    public IEnumerable<AITool> GetTools() => throw new NotImplementedException();

    [Description("Используй если надо узнать текущуюю дату и время")]
    public String GetNowTimeAndDate()
    {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    [Description("Используй чтоб создать событие записать назначить")]
    public String CreateEvent()
    {
        return "";
    }
    
    [Description("Используй чтоб получить данные о всех назначеных событиях")]
    public String GetAllEvents()
    {
        return "";
    }
}
