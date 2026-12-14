using AiBotConsolePrototype.Models;
using BotGeneralLib.Interfaces;
using BotGeneralLib.SharedDtos;
using Khonshu.Common;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
namespace AiBotConsolePrototype;
using BotGeneralLib.Shared;

internal sealed class Program
{
    private static void Main(String[] args)
    {
        InitServices();
        var bot = Di.Get<TelegramBotHandler>();
        
        bot.StartBot();
        Console.ReadKey();
    }

    private static void InitServices()
    {
        Di.Init(s => {

            s.AddSingleton<ReadOnlyConfig>(new ReadOnlyConfig("config.json"));
            s.AddSingleton<IBotHandler, BotMessageHandler>();
            s.AddSingleton<IBotLogger, ConsoleBotLogger>();

            s.AddSingleton<TelegramBotClientOptions>(sp => {
                ReadOnlyConfig config = sp.GetRequiredService<ReadOnlyConfig>();
                String token = config.GetSection(Constants.TelegramTokenSectionKey)!;

                return new TelegramBotClientOptions(token);
            });

            s.AddSingleton<ReceiverOptions>(sp => new ReceiverOptions()
            {
                AllowedUpdates = [UpdateType.BusinessMessage],
                DropPendingUpdates = true,
            });

            s.AddSingleton<TelegramBotHandler>();

        });

    }

}

