using IncidentIQ.Core.Configuration;
using IncidentIQ.Core.Interfaces;
using IncidentIQ.Infrastructure.AI.Plugins;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace IncidentIQ.Infrastructure.AI.Services
{
    public class AIService : IAIService
    {
        private readonly IOptions<AIOptions> _AIOptions;
        private readonly Kernel _kernel;
        
        private readonly IChatCompletionService _chatCompletionService;

        private readonly StatisticsPlugin _statisticsPlugin;

        OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings() { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };

        public AIService(IOptions<AIOptions> AIOptions, Kernel kernel, IChatCompletionService chatCompletionService, StatisticsPlugin statisticsPlugin)
        {
            _AIOptions = AIOptions;
            _kernel = kernel;
            _chatCompletionService = chatCompletionService;
            _statisticsPlugin = statisticsPlugin;

            RegisterPlugins();
        }

        public async Task<string> AskAsync(string prompt)
        {
            ChatHistory history = new();
            history.AddSystemMessage(_AIOptions.Value.SystemPrompt);
            history.AddUserMessage(prompt);
            
            var response = await this._chatCompletionService.GetChatMessageContentAsync(
                                    chatHistory: history,
                                    executionSettings: settings,
                                    kernel: _kernel);
            
            return response.Content ?? string.Empty;
        }

        private void RegisterPlugins()
        {
            _kernel.Plugins.AddFromObject(_statisticsPlugin);
        }
    }
}
