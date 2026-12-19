using BotGeneralLib.Shared.Enums;
namespace BotGeneralLib.Shared.Storage.Ef.Tables;

public sealed class Message
{
    public Int64 MessageId { get; set; }
    public String MessageText { get; set; } = null!;
    public String? DataContentsPaths { get; set; }
    public Int64 ChatId { get; set; }
    public Person Person { get; set; } = null!;
    public MessageRole Role { get; set; }
    public Int32? TelegramMessageId { get; set; }
    
    public DateTime CratedAt { get; set; } =  DateTime.Now;
}
