using System.Collections.Concurrent;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Shared;

public sealed class AiMessageBatcher
{
    private readonly ConcurrentDictionary<Int64, MessageBatch> messageBatcher = new();
    
    private readonly ITelegramMessageSender sender;
    private readonly IAiProvider provider;
    private readonly IBotLogger? logger;

    public AiMessageBatcher(ITelegramMessageSender sender, IAiProvider provider, IBotLogger? logger = null)
    {
        this.sender = sender;
        this.provider = provider;
        this.logger = logger;
    }

    public async Task CreateOrAddMessageAsync(Int64 chatId, String businessId, RequestForAi requestForAi, CancellationToken cancellationToken = default)
    {
        var batch = messageBatcher.GetOrAdd(chatId, id =>  new MessageBatch(sender, provider, businessId, id, logger));
        await batch.AddMessageItem(requestForAi, cancellationToken);
    }
}
