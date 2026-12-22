using System.Text.Json.Serialization;
using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Shared;

[JsonSerializable(typeof(EventInitial))]
public partial class EventJsonContext : JsonSerializerContext {}