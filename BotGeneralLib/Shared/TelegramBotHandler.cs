using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
namespace BotGeneralLib.Shared;

public sealed class TelegramBotHandler
{
    private readonly IBotHandler messageMaster;
    private CancellationTokenSource? cts = new();
    
    private readonly TelegramBotClient botClient;
    private readonly ReceiverOptions receiverOptions;
    
    private readonly IBotLogger? logger;
    
    [ActivatorUtilitiesConstructor]
    public TelegramBotHandler(IBotHandler handler,TelegramBotClientOptions botClientOptions, ReceiverOptions options, IBotLogger? logger = null)
    {
        messageMaster = handler;
        receiverOptions = options;
        botClient = new TelegramBotClient(botClientOptions)
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        
        this.logger = logger;
    }
    
    
    public TelegramBotHandler(BotConfiguration botConfiguration)
        : this(
        handler: botConfiguration.MessageMaster, 
        botClientOptions:botConfiguration.BotClientOptions, 
        options:botConfiguration.ReceiverOptions, 
        logger: botConfiguration.Logger)
    {
    }

    public async Task<User> GetMeAsync() => await botClient.GetMe();

    public void StartBot()
    {
        if (cts is null || cts.IsCancellationRequested)
        {
            cts = new CancellationTokenSource();
        }
        
        botClient.StartReceiving
            (
             updateHandler: messageMaster.MessageHandlerAsync,
             errorHandler: messageMaster.ErrorHandlerAsync,
             receiverOptions: receiverOptions,
             cts!.Token
            );
        
        LogIfLoggerExist($"Бот запущен успешно -{DateTime.Now.ToLongTimeString()}");
    }

    public void StopBot()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
        LogIfLoggerExist($"Бот остановлен -{DateTime.Now.ToLongTimeString()}");
    }

    private void LogIfLoggerExist(ReadOnlySpan<Char> message)
    {
        if(logger is null)
            return;
        
        logger.Log(message);
    }
}
