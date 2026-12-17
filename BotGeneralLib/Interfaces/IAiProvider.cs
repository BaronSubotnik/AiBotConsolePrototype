using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Interfaces;

public interface IAiProvider
{
    Task<String> RequestForAi(RequestForAi request, CancellationToken ct);

}
