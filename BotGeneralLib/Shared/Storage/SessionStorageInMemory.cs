using System.Collections.Concurrent;
using BotGeneralLib.SharedDtos;
using Telegram.Bot.Types;
namespace BotGeneralLib.Shared.Storage;

public sealed class SessionStorageInMemory
{
    private readonly ConcurrentDictionary<Int64, TelegramChatSession> storage = new();

    public IReadOnlyDictionary<Int64, TelegramChatSession> Storage => storage;

    public TelegramChatSession this[Int64 chatId]
    {
        get => storage[chatId];
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            storage[chatId] = value;                                                
        }
    }

    public Boolean ContainsKey(Int64 chatId) => storage.ContainsKey(chatId);

    public Boolean TryGetValue(Int64 chatId, out TelegramChatSession session)
    {
        return storage.TryGetValue(chatId, out session!);
    }




    public Boolean TryAddMessageInChat(Int64 chatId, MessageInTelegramChat message)
    {
        if(!TryGetValue(chatId, out var session))
            return false;
        
        storage[chatId].Messages.Add(message);
        return true;
    }

    public void AddMessageInChat(Int64 chatId, MessageInTelegramChat message)
    {
        storage[chatId].Messages.Add(message);
    }
    
    public Boolean TryAddMessageInChat(Int64 chatId, List<MessageInTelegramChat> messages)
    {
        if(!TryGetValue(chatId, out var session))
            return false;
        
        storage[chatId].Messages.AddRange(messages);
        return true;
    }
    
    public void AddMessageInChat(Int64 chatId, List<MessageInTelegramChat> messages)
    {
        storage[chatId].Messages.AddRange(messages);
    }


    public Boolean TryAddNewValue(Int64 chatId, List<MessageInTelegramChat> messages) => storage.TryAdd(chatId, new TelegramChatSession
    {
        IsMuted = false,
        Messages = messages
    });

    
    public Boolean TryAddNewValue(Int64 chatId, TelegramChatSession session) => storage.TryAdd(chatId, session);

    public TelegramChatSession GetOrCreateSession(Int64 chatId) => storage.GetOrAdd(chatId, new TelegramChatSession
    {
        IsMuted = false,
        Messages = []
    });

    public void ChangeMuteFlag(Int64 chatId)
    {
        var changeValue = storage.GetValueOrDefault(chatId);
        if(changeValue is null)
            return;
        
        changeValue.IsMuted = !changeValue.IsMuted;
    }

  
    
    
    
    
}
