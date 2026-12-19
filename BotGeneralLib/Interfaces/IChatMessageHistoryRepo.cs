using BotGeneralLib.SharedDtos;
namespace BotGeneralLib.Interfaces;

public interface IChatMessageHistoryRepo
{
    ValueTask<List<MessageInTelegramChat>> GetMessagesAsync(Int64 chatId, CancellationToken ct = default);

    ValueTask AddMessageInChatAsync(Int64 chatId, MessageInTelegramChat message, CancellationToken ct = default);

    ValueTask CrateUserIfNotExistAsync(CreatingUserDto newUser, CancellationToken ct = default);
    ValueTask ChangeMutePersonAsync(Int64 chatId, CancellationToken ct = default);
}
