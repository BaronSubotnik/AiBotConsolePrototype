namespace BotGeneralLib.Shared.Storage.Ef.Tables;

public sealed class Person
{
    public Int64 PersonId { get; set; }
    public String? Username { get; set; }
    public String? FirstName { get; set; } = null!;
    public String? LastName { get; set; }
    public Int64 ChatId { get; set; }
    public Int64 TelegramUserId { get; set; }
    public Boolean IsMuted { get; set; } = false;
    public List<Message> Messages { get; set; } = [];

}
