using System.Text.Json.Serialization;
using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Others;

[JsonSerializable(typeof(EventInitial))]
public partial class EventJsonContext : JsonSerializerContext {}