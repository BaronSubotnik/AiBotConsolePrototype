using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Shared.Storage;

public sealed class StorageRepository : IChatMessageHistoryRepo
{
    private readonly SessionStorageInMemory storage;
    private readonly IBotLogger? logger;
    
    public StorageRepository(SessionStorageInMemory storage, IBotLogger? logger = null)
    {
        this.storage = storage;
        this.logger = logger;
    }

    public ValueTask<List<MessageInTelegramChat>> GetMessagesAsync(Int64 chatId, CancellationToken ct = default)
    {
        var messagesList = storage.GetOrCreateSession(chatId).Messages;
        
        return ValueTask.FromResult(messagesList);
    }
    
    public ValueTask AddMessageInChatAsync(Int64 chatId, MessageInTelegramChat message, CancellationToken ct = default)
    {
        storage.AddMessageInChat(chatId, message);
        
        return ValueTask.CompletedTask;
    }
    public ValueTask CrateUserIfNotExistAsync(CreatingUserDto newUser, CancellationToken ct = default)
    {
        if(storage.ContainsKey(newUser.ChatId))
            return ValueTask.CompletedTask;

        var added = storage.TryAddNewValue(newUser.ChatId, []);
        return ValueTask.CompletedTask;
    }
    public ValueTask ChangeMutePersonAsync(Int64 chatId, CancellationToken ct = default)
    {
        storage.ChangeMuteFlag(chatId);
        return ValueTask.CompletedTask;
    }


}
