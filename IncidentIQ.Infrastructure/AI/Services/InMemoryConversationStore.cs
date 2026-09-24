using System.Collections.Concurrent;
using IncidentIQ.Infrastructure.AI.Interfaces;
using Microsoft.SemanticKernel.ChatCompletion;

namespace IncidentIQ.Infrastructure.AI.Services
{
    public class InMemoryConversationStore : IConversationStore
    {
        private readonly ConcurrentDictionary<string, ChatHistory> _conversations = new();

        public ChatHistory GetOrCreate(string conversationId)
        {
            return _conversations.GetOrAdd(conversationId, new ChatHistory());
        }
    }
}
