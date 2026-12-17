using BotGeneralLib.Interfaces;
using Khonshu.ObamaGemini;
namespace BotGeneralLib.Shared;

public sealed class MessageValidator
{
    private readonly IBotLogger logger;
    private readonly ObamaAgentII aiAgent;

    public MessageValidator(IBotLogger logger, ObamaAgentII aiAgent)
    {
        this.logger = logger;
        this.aiAgent = aiAgent;
    }
}
