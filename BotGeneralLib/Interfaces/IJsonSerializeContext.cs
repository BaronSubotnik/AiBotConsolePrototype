using System.Text.Json.Serialization.Metadata;
namespace BotGeneralLib.Interfaces;

public interface IJsonSerializeContext<TJsonItem> where TJsonItem : IJsonSerializeContext<TJsonItem>
{
    static abstract JsonTypeInfo<TJsonItem> JsonTypeInfo { get; }
}
