using BotGeneralLib.Extensions;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared.Enums;
using BotGeneralLib.SharedDtos;
using Khonshu.ObamaGemini;
using Khonshu.ObamaGemini.AiDto;
namespace BotGeneralLib.Shared;

public sealed class AiProvider : IAiProvider
{
    private readonly ObamaAgentII aiAgent;
    private readonly IBotLogger? logger;
    private readonly IChatMessageHistoryRepo repository;

    public AiProvider(ObamaAgentII aiAgent, IChatMessageHistoryRepo repository, IBotLogger? logger = null)
    {
        this.aiAgent = aiAgent;
        this.logger = logger;
        this.repository = repository;
    }

    public async Task<String> RequestForAi(RequestForAi request, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.RequestText);

        await aiAgent.ForcedCreatingSessionAsync();
        
        aiAgent.ClearHistory();
        
        await repository.CrateUserIfNotExistAsync(new CreatingUserDto()
        {
            ChatId = request.ChatId,
            User = request.User
        }, ct);

        var messagesInChat = await repository.GetMessagesAsync(chatId: request.ChatId, ct: ct);
        
        aiAgent.SetHistory(messagesInChat.AsChatMessages());

        await repository.AddMessageInChatAsync(request.ChatId, new MessageInTelegramChat()
        {
            MessageText = request.RequestText,
            MessageRole = MessageRole.Person
        }, ct);
        
        String prompt = request.RequestText;

        if (request.User is {} user)
        {
            prompt = $"Имя:{user.FirstName}|LastName:{user.LastName}|FirstName:{user.FirstName}|ChatId:{request.ChatId}|Сообщение:{request.RequestText}";
            logger?.Log($" + Сообщение: {prompt}");
        }
        
        String responseFromAi = await aiAgent.UniversalSendMessageAsync(new AiRequest(prompt: prompt, dataBytesContentList: request.DataBytesList));
        
        await repository.AddMessageInChatAsync(request.ChatId, new()
        {
            MessageText =  responseFromAi,
            MessageRole = MessageRole.Agent
        }, ct);
        
        logger?.Log($" ++  Ответ от ИИ - {responseFromAi}");
        return responseFromAi;
    }
}
