namespace BotGeneralLib.Interfaces;

public interface IEventProvider
{
    public ValueTask<String> CreateEventAsync<TInit>(TInit initial, CancellationToken cancellationToken = default) where TInit : IEventCreater, IJsonSerializeContext<TInit>;
    public ValueTask<String> GetAllEventsAsync(CancellationToken ct = default);
}
