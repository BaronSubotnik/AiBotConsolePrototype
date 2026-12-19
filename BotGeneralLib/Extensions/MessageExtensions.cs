using System.Runtime.InteropServices;
using BotGeneralLib.Shared.Enums;
using BotGeneralLib.SharedDtos;
using Microsoft.Extensions.AI;
namespace BotGeneralLib.Extensions;

public static class MessageExtensions
{
    extension(List<MessageInTelegramChat> storageMessages)
    {
        public List<ChatMessage> AsChatMessages()
        {
            if (storageMessages.Count == 0)
                return [];
            
            var resultList = new List<ChatMessage>(storageMessages.Count);

            Span<MessageInTelegramChat> spanArray = CollectionsMarshal.AsSpan(storageMessages);

            foreach (ref readonly MessageInTelegramChat messageItem in spanArray)
            {
                resultList.Add(GetChatMessage(messageItem));
            }
            
            return resultList;
        }
        
    }

    private static ChatMessage GetChatMessage(in MessageInTelegramChat message)
    {
        var role = message.MessageRole switch
        {
            MessageRole.Person => ChatRole.User,
            MessageRole.Agent => ChatRole.Assistant,
            _ => ChatRole.User
        };

        return new ChatMessage(role, message.MessageText);
    }
}
