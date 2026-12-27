using System.Runtime.Serialization;
using System.Text.Json;
using AiBotConsolePrototype.Models;
using BotGeneralLib.Interfaces;
using BotGeneralLib.Shared.Storage;
using BotGeneralLib.Shared.Storage.Ef;
using BotGeneralLib.Shared.Storage.Ef.Repositoryes;
using BotGeneralLib.Shared.ValidateRules;
using Khonshu.Common;
using Khonshu.Constants;
using Khonshu.Interfaces;
using Khonshu.ObamaGemini;
using Khonshu.ObamaGemini.ObamaAgentTools;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
namespace AiBotConsolePrototype;
using BotGeneralLib.Shared;

internal sealed class Program
{

    private static readonly Boolean IsUseDb = true;
    private static async Task Main()
    {
        var options = await IdentifyUserAsync();
        InitServices(options);
        await MigrateAsync();
        var bot = Di.Get<TelegramBotHandler>();
        
        bot.StartBot();
        var me = await bot.GetMeAsync();
        Console.WriteLine($"Bot started at {me.Username}");
        Console.WriteLine("Нажмите любую клавишу чтоб закрыть");
        Console.ReadKey();
    }

    private static void InitServices(AppOptions options)
    {
        Di.Init(s => {

            // s.AddSingleton<ReadOnlyConfig>(new ReadOnlyConfig(Constants.ConfigAbsolutPath));

            s.AddSingleton<GenerateImageTool>(provider => new GenerateImageTool(cloudFlareApiToken: options.CloudFlareApiKey, cloudFlareAccountId: options.CloudFlareAccauntId, provider.GetRequiredService<ITelegramMessageSender>(), provider.GetRequiredService<IBotLogger>()));
            
            s.AddSingleton(options);

            
            s.AddSingleton<IBotLogger, ConsoleBotLogger>();

            s.AddSingleton<TelegramBotClientOptions>(sp => {
                var appOptions = sp.GetRequiredService<AppOptions>();
                return new TelegramBotClientOptions(appOptions.TelegramToken);
            });

            s.AddSingleton(new ReceiverOptions()
            {
                AllowedUpdates = [UpdateType.BusinessMessage],
                DropPendingUpdates = true,
            });
            
            s.AddSingleton<ITelegramBotClient,TelegramBotClient>(sp => new TelegramBotClient(sp.GetRequiredService<TelegramBotClientOptions>())
            {
                Timeout = TimeSpan.FromMinutes(10),
            });

            if (IsUseDb)
            {
                s.AddDbContextFactory<TelegramBotDbContext>(optiobns => optiobns.UseSqlite($"Data Source={Constants.PathToSqliteDbFile}", b => b.MigrationsAssembly("BotGeneralLib")));

                s.AddSingleton<IChatMessageHistoryRepo, TelegramMessageRepo>();
                
            }
            else
            {
                s.AddSingleton<SessionStorageInMemory>();
            
                s.AddSingleton<IChatMessageHistoryRepo, StorageRepository>();
            }
            
            s.AddSingleton<InitialObamaAgentOptions>(provider => {
                var config = provider.GetRequiredService<AppOptions>();

                return new()
                {
                    AgentName = Constants.BotName,
                    AiModel = "@cf/qwen/qwen3.8-27b",
                    ApiKey = config.CloudFlareApiKey,
                    ApiServerUrl = new Uri(CommonKhonshuConst.Endponit.GetCloudFareEndpoint(config.CloudFlareAccauntId)),
                    //MaxOutputToken = Int32.MaxValue,
                    ReasoningEffort = ReasoningEffort.Medium,
                    Temperature = 0.3f,
                    SystemInstruction = Constants.BuildSystemInstruction(config.BotInstructions),
                    RetryPolicy = 0
                };
            });

            s.AddSingleton<ObamaAgentII>(opt => {
                var agentOptions = opt.GetRequiredService<InitialObamaAgentOptions>();
                var agentTools = opt.GetRequiredService<IAgentTools>();
                
                return new ObamaAgentII(agentOptions, agentTools);
            });
            
            s.AddSingleton<IAiProvider, AiProvider>();
            
            s.AddSingleton<ITelegramMessageSender, TelegramMessageSender>();

            s.AddSingleton<AiMessageBatcher>();

            s.AddSingleton<IMessageRule, WordRule>();
            
            s.AddSingleton<MessageValidator>();
            
            s.AddSingleton<IMessageHandler, BotMessageHandler>();

            s.AddSingleton<TelegramBotHandler>();

            s.AddSingleton<IAgentTools, AgentTools>();

            s.AddSingleton<IEventProvider, FileEventCreator>();

            if (options.ExaSearchApiKey is { } apiKey && !String.IsNullOrWhiteSpace(apiKey))
            {
                s.AddSingleton(new ExaWebSearchTool(apiKey));
            }
        });

    }

    private static async ValueTask MigrateAsync()
    {
        if (!IsUseDb)
            return;
        
        var factory = Di.Get<IDbContextFactory<TelegramBotDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        await db.Database.MigrateAsync();
        
    }

    private static async Task<AppOptions> IdentifyUserAsync()
    {
        Console.WriteLine("Использовать параметры по умолчанию из config.json? [y/n]?");
        if (IsYesUserInput())
        {
            if (!File.Exists(Constants.ConfigAbsolutPath))
            {
                await File.WriteAllTextAsync(Constants.ConfigAbsolutPath, Constants.EmptyConfigStruct);
                throw new FileNotFoundException($"Создан шаблон конфига: {Constants.ConfigAbsolutPath}. Заполните его перед запуском.");
            }
            
            
            ReadOnlyConfig configReader = new ReadOnlyConfig(Constants.ConfigAbsolutPath);
            return new AppOptions()
            {
                TelegramToken = (configReader.GetSection(Constants.TelegramTokenSectionKey) is {} token && !String.IsNullOrEmpty(token)) ? token : throw new ArgumentException("Телеграм токен в конфиге не найден"),
                BotInstructions = (configReader.GetSection(Constants.BotInstructionsSectionKey) is {} instruction && !String.IsNullOrEmpty(instruction)) ? instruction : Constants.DefaultPrompt,
                CloudFlareAccauntId = (configReader.GetSection(Constants.CloudFlareAccountIdSectionKey) is {} flareId && !String.IsNullOrEmpty(flareId)) ? flareId : throw new ArgumentException("CloudFlareAccauntId не найден"),
                CloudFlareApiKey = (configReader.GetSection(Constants.CloudFlareApiKeySectionKey) is {} apiKeyFlaer && !String.IsNullOrEmpty(apiKeyFlaer)) ? apiKeyFlaer: throw new ArgumentException("Ключ Api CloudFlare не найден!"),
                ExaSearchApiKey = (configReader.GetSection(Constants.ExaSearchApiKeySectionKey) is {} exaApiKey && !String.IsNullOrEmpty(exaApiKey)) ? exaApiKey : null
            };
        }

        if (File.Exists(Constants.CustomOptionsPath))
        {
            Console.WriteLine("Загрузить параметры из файла customOptions.json? [y/n]?");
            if (IsYesUserInput())
            {
                return await GetOptionsFromFileAsync();
            }
        }

        Console.WriteLine("Регистрация");

        String telegramApiKey = GetTextItem("Введите коректный Api token вашего телеграм бота с активированной функциией секретаря");
        String cloudFlareApiKEy = GetTextItem("Введите коректный Api token от вашего CloudFlare аккаунта");
        String cloudFlareAccountId = GetTextItem("Введите коректный Id вашего аккаунта CloudFlare");

        Console.WriteLine("Введите инструкцию для бота или Enter для использованию инструкции по умолчанию");
        String? instructionInput = Console.ReadLine();

        AppOptions newOptions = new()
        {
            TelegramToken = telegramApiKey,
            CloudFlareAccauntId = cloudFlareAccountId,
            CloudFlareApiKey = cloudFlareApiKEy,
            BotInstructions = String.IsNullOrWhiteSpace(instructionInput) ? Constants.DefaultPrompt : instructionInput,
        };

        await SaveInFileIfUserApproveAsync(newOptions);
        
        return newOptions;

    }

    private static Boolean IsYesUserInput()
    {
        var yesOrAnyInfo = Console.ReadKey();
        Console.WriteLine();
        Char yesOrAnyChar = Char.ToLowerInvariant(yesOrAnyInfo.KeyChar);
        return yesOrAnyChar == 'y' || yesOrAnyChar == 'н';
    }

    private static String GetTextItem(String message)
    {
        String? resultValue;
        Int16 spinCount = 0;
        while (true)
        {
            if (spinCount > 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(spinCount > 3 ? message.ToUpperInvariant() : message);
                Console.ResetColor();
            }
            else 
                Console.WriteLine(message);
            
            resultValue = Console.ReadLine();

            spinCount++;
            if(!String.IsNullOrWhiteSpace(resultValue) && resultValue.Length > 3)
                break;
        }
        return resultValue.Trim();
    }

    private static async Task SaveInFileIfUserApproveAsync(AppOptions options)
    {
        Console.WriteLine($"Сохранить в файл {Constants.CustomOptionsPath} [y/n]?");
        if (!IsYesUserInput())
            return;

        Console.WriteLine("Сохраняю");
        await SerializeInFileAsync(options);
    }

    private static async Task SerializeInFileAsync(AppOptions options)
    {
        await using var fs = new FileStream(Constants.CustomOptionsPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite, bufferSize:4096, useAsync:true);
        await JsonSerializer.SerializeAsync(fs, options, AppOptionsJsonContext.Default.AppOptions);
    }

    private static async Task<AppOptions> GetOptionsFromFileAsync()
    {
        await using var fs = File.OpenRead(Constants.CustomOptionsPath);
        AppOptions? desirializedOptions = await JsonSerializer.DeserializeAsync<AppOptions>(fs, AppOptionsJsonContext.Default.AppOptions);
        if (desirializedOptions is null)
            throw new SerializationException("Ошибка сериализации");
        
        return desirializedOptions;
    }
    
    
}

