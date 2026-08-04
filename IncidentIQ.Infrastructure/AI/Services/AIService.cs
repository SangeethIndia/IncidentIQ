using IncidentIQ.Core.Configuration;
using IncidentIQ.Core.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel.ChatCompletion;

namespace IncidentIQ.Infrastructure.AI.Services
{
    public class AIService : IAIService
    {
        private readonly IOptions<AIOptions> _AIOptions;
        private readonly IChatCompletionService _chatCompletionService;

        public AIService(IOptions<AIOptions> AIOptions, IChatCompletionService chatCompletionService)
        {
            this._AIOptions = AIOptions;
            this._chatCompletionService = chatCompletionService;
        }

        public async Task<string> AskAsync(string prompt)
        {
            ChatHistory history = new();
            history.AddSystemMessage(_AIOptions.Value.SystemPrompt);
            history.AddUserMessage(prompt);
            var response = await this._chatCompletionService.GetChatMessageContentAsync(history);
            return response.Content ?? string.Empty;
        }
    }
}
