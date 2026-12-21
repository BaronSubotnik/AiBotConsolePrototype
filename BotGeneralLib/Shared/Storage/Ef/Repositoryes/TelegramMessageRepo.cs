using System.Runtime.InteropServices;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared.Storage.Ef.Tables;
using BotGeneralLib.SharedDtos;
using Microsoft.EntityFrameworkCore;
namespace BotGeneralLib.Shared.Storage.Ef.Repositoryes;

public sealed class TelegramMessageRepo : IChatMessageHistoryRepo
{
    private readonly IDbContextFactory<TelegramBotDbContext> dbContextFactory;
    private IBotLogger? logger;

    public TelegramMessageRepo(IDbContextFactory<TelegramBotDbContext> dbContextFactory, IBotLogger? logger = null)
    {
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
    }
    
    private async Task<TelegramBotDbContext> GetDbContextAsync(CancellationToken ct = default) => await dbContextFactory.CreateDbContextAsync(ct);

    public async ValueTask<List<MessageInTelegramChat>> GetMessagesAsync(Int64 chatId, CancellationToken ct = default)
    {
        await using var db = await GetDbContextAsync(ct);
        var messages =  await db.Messages.AsNoTracking().Where(m => m.ChatId == chatId).OrderBy(o => o.CratedAt).Select(s => new MessageInTelegramChat()
        {
            MessageText = s.MessageText,
            MessageRole = s.Role,
        }).ToListAsync(ct);
        
        logger?.Log($"Достал {messages.Count} сообщений из чата: {chatId} \n");
        
        foreach (ref readonly var i in CollectionsMarshal.AsSpan(messages))
        {
            logger?.Log($"Сообщение {i.MessageText} от {i.MessageRole.ToString()}");
        }
        
        return messages;
    }
    public async ValueTask AddMessageInChatAsync(Int64 chatId, MessageInTelegramChat message, CancellationToken ct = default)
    {
        await using var db = await GetDbContextAsync(ct);

        var newMessage = new Message()
        {
            ChatId = chatId,
            MessageText = message.MessageText,
            Role = message.MessageRole,
        };
        
        await db.Messages.AddAsync(newMessage, ct);
        
        await db.SaveChangesAsync(ct);
        
        logger?.Log($"Добавил новое сообщение {newMessage.MessageText}, в чат {newMessage.ChatId}");
    }

    public async ValueTask CrateUserIfNotExistAsync(CreatingUserDto newUser, CancellationToken ct = default)
    {
        await using var db = await GetDbContextAsync(ct);

        if (await db.Persons.AsNoTracking().AnyAsync(a => a.ChatId == newUser.ChatId, cancellationToken: ct))
        {
            logger?.Log($"пользователь {newUser.User?.Username}:{newUser.ChatId} уже создан");
            return;
        }
           

        await db.Persons.AddAsync(new Person()
        {
            ChatId = newUser.ChatId,
            FirstName = newUser.User?.FirstName,
            Username = newUser.User?.Username,
            LastName = newUser.User?.LastName,
            TelegramUserId = newUser.User?.Id is {} id ? id : -1
        }, ct);

        await db.SaveChangesAsync(ct);
        
        logger?.Log($"Создал нового пользователя {newUser.ChatId} | {newUser.User?.Username} | {newUser.User?.Id}| {newUser.User?.FirstName} | {newUser.User?.LastName} ");
    }

    public async ValueTask ChangeMutePersonAsync(Int64 chatId, CancellationToken ct = default)
    {
        await using var db = await GetDbContextAsync(ct);
        await db.Persons.Where(w => w.ChatId == chatId).ExecuteUpdateAsync(e => e.SetProperty(s => s.IsMuted, p => !p.IsMuted ), cancellationToken: ct);
    }
}
