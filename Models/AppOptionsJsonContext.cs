using System.Text.Json.Serialization;
using BotGeneralLib.SharedDtos;
namespace AiBotConsolePrototype.Models;

[JsonSerializable(typeof(AppOptions))]
public partial class AppOptionsJsonContext : JsonSerializerContext
{
    
}
