namespace BotGeneralLib.Interfaces;

public interface IEventProvider
{
    public ValueTask<String?> TryCreateEventAsync<TInit>(in TInit initial, CancellationToken cancellationToken) where TInit : IEventCreater;
    public ValueTask<List<String>> GetAllEventsAsync();
}
