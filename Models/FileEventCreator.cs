using System.Text.Json;
using System.Text.Json.Serialization;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared;
namespace AiBotConsolePrototype.Models;

public sealed class FileEventCreator : IEventProvider
{
    private const String EventPath = "events.txt";
    private const String JsonEventPath = "events.json";
    private readonly SemaphoreSlim semaphoreSlim = new(1, 1);
    
    public async ValueTask<String> CreateEventAsync<TInit>(TInit initial, CancellationToken cancellationToken = default) where TInit : IEventCreater, IJsonSerializeContext<TInit>
    {
        await semaphoreSlim.WaitAsync(cancellationToken);
        try
        {
            await using var stream = new FileStream(JsonEventPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite, bufferSize:4096, useAsync: true);
            await JsonSerializer.SerializeAsync(stream, initial, TInit.JsonTypeInfo, cancellationToken: cancellationToken);
            stream.WriteByte((Byte)'\n');

            await File.AppendAllTextAsync(EventPath, $"[+] {initial.GetName()} \n-{initial.GetDescription()}\n - Date:{initial.GetOccurenceOn():F}\n", cancellationToken);
            return $"Событие {initial.GetName()} на {initial.GetOccurenceOn().ToLongDateString()} успешно созданно!";
        }
        finally
        {
            semaphoreSlim.Release();
        }
        
    }
    public async ValueTask<String> GetAllEventsAsync(CancellationToken ct = default)
    {
        await semaphoreSlim.WaitAsync(cancellationToken: ct);
        try
        {
            if (!File.Exists(JsonEventPath))
                return "Событий еще нет";
            return await File.ReadAllTextAsync(JsonEventPath, ct);
        }
        finally
        {
            semaphoreSlim.Release();
        }
    }
}


