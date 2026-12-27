using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;
using BotGeneralLib.Shared.Enums;
using BotGeneralLib.SharedDtos;
using Microsoft.Extensions.AI;
using Mscc.GenerativeAI.Types;
using ChatMessage=Microsoft.Extensions.AI.ChatMessage;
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
                resultList.Add(GetChatMessage(in messageItem));
            }
            
            return resultList;
        }

        [Obsolete("Пока не реализован должным образом")]
        public List<MessageInTelegramChat> CutExcessAboveTokenLimit(Int32 maxTokenLimit)
        {
            Int32 maxCharsLimit = maxTokenLimit * 2;
            Int32 charactersCount = 0;
            
            foreach (ref readonly var i in CollectionsMarshal.AsSpan(storageMessages))
            {
                charactersCount += i.MessageText.Length;
            }

            if (charactersCount < maxCharsLimit)
                return storageMessages;
            
            StringBuilder sb = new();


            String splitSymbol = "-|-";
            
            
            var currentCollection = CollectionsMarshal.AsSpan(storageMessages);

            for (Int32 i = 0; i < currentCollection.Length; i++)
            {
                if(i == 0)
                    continue;
                
                sb.Append(currentCollection[i].MessageText).Append(splitSymbol);
            }

            Int32 differenceCurrentAndMaxLimit = sb.Length - maxTokenLimit;
            
            Char[] allMessagesChars = ArrayPool<Char>.Shared.Rent(sb.Length);
            try
            {
                for (Int32 i = 0; i < sb.Length; i++)
                {
                    allMessagesChars[i] = sb[i];
                }
                
                Span<Char> allMessagesCharsSpan = allMessagesChars.AsSpan(0, sb.Length);
                var a = allMessagesCharsSpan.Split(splitSymbol);

                
            }
            finally
            {
                ArrayPool<Char>.Shared.Return(allMessagesChars);
            }

            return storageMessages;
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
