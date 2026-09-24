using IncidentIQ.Core.Configuration;
using IncidentIQ.Core.Interfaces;
using IncidentIQ.Infrastructure.AI.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace IncidentIQ.Infrastructure.AI.Services
{
    public class AIService : IAIService
    {
        private readonly Kernel _kernel;
        private readonly IOptions<AIOptions> _AIOptions;
        private readonly IConversationStore _conversationStore;
        private readonly IChatCompletionService _chatCompletionService;

        public AIService(Kernel kernel, IOptions<AIOptions> AIOptions, IConversationStore conversationStore, IChatCompletionService chatCompletionService)
        {
            _kernel = kernel;
            _AIOptions = AIOptions;
            _conversationStore = conversationStore;
            _chatCompletionService = chatCompletionService;
        }

        public async Task<string> AskAsync(string conversationId, string prompt)
        {
            ChatHistory history = _conversationStore.GetOrCreate(conversationId);

            if (history.Count == 0)
            {
                history.AddSystemMessage(_AIOptions.Value.SystemPrompt);
            }

            history.AddUserMessage(prompt);

            OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings() { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };

            var response = await this._chatCompletionService.GetChatMessageContentAsync(
                                    chatHistory: history,
                                    executionSettings: settings,
                                    kernel: _kernel);

            history.AddAssistantMessage(response.Content ?? string.Empty);

            return response.Content ?? string.Empty;
        }
    }
}
