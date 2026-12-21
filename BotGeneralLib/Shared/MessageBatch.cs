using System.Runtime.InteropServices;
using System.Text;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Khonshu.ObamaGemini.AiDto;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
namespace BotGeneralLib.Shared;

public sealed class MessageBatch
{
    private ITelegramMessageSender sender;
    private IBotLogger? logger;
    private IAiProvider provider;

    private readonly String bussinessId;
    private readonly Int64 targetChatId;

    
    private  List<RequestForAi> TargetMessages { get; init; } = [];

    public Boolean IsRun { get; private set; } = false;
    private readonly SemaphoreSlim semaphoreSlim = new(1,1);

    public MessageBatch(ITelegramMessageSender sender, IAiProvider provider,String bussinessId,Int64 targetChatId, IBotLogger? logger = null, List<RequestForAi>? targetMessages = null)
    {
        this.sender = sender;
        this.provider = provider;
        this.logger = logger;
        this.bussinessId = bussinessId;
        this.targetChatId = targetChatId;
        
        if(targetMessages is not null)
            this.TargetMessages = targetMessages;
    }

    private async Task SendMessageAsync(CancellationToken ct = default)
    {
        await semaphoreSlim.WaitAsync(ct);
        RequestForAi finalRequest;
        try
        {
            StringBuilder sb = new();
            List<ReadOnlyMemory<Byte>> dataBytes = [];
            User? currentUser = null!;
        
            foreach (ref readonly var message in CollectionsMarshal.AsSpan(TargetMessages))
            {
                sb.Append(message.RequestText);
                sb.Append(' ');
                dataBytes.AddRange(message.DataBytesList);
            
                if(message.User is not null)
                    currentUser = message.User;
            }
            
            finalRequest = new RequestForAi()
            {
                RequestText = sb.ToString(),
                User = currentUser,
                DataBytesList = dataBytes,
                ChatId = targetChatId
            };
            
        }
        finally
        {
            IsRun = false;
            TargetMessages.Clear();
            semaphoreSlim.Release();
        }
        
        String aiResponse = await provider.RequestForAi(finalRequest, ct);

        await sender.SendTextMessageAsync(new TelegramTextMessage()
        {
            MessageText = aiResponse,
            BussinessId = bussinessId,
            ParseMode = ParseMode.None,
            InChatId = targetChatId
        }, cancellationToken: ct);
        
    }
    
    public async Task AddMessageItem(RequestForAi message, CancellationToken ct = default)
    {
        await semaphoreSlim.WaitAsync(ct);
        try
        {
            TargetMessages.Add(message);
            _ = FlushAsync(ct);
        }
        finally
        {
            semaphoreSlim.Release();
        }
    }

    private async Task FlushAsync(CancellationToken ct = default)
    {
        if(IsRun)
            return;


        try
        {
            IsRun = true;
            await Task.Delay(TimeSpan.FromSeconds(7), ct);
            await SendMessageAsync(ct);
        }
        catch (OperationCanceledException) {}
        catch (Exception ex)
        {
            logger?.Log($"Ошибка {ex.InnerException} сказала {ex.Message}");
        }
    }

}
