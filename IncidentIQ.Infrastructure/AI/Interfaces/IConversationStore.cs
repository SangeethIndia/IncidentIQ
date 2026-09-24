using Microsoft.SemanticKernel.ChatCompletion;

namespace IncidentIQ.Infrastructure.AI.Interfaces
{
    public interface IConversationStore
    {
        ChatHistory GetOrCreate(string conversationId);
    }
}
