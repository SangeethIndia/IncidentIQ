using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using IncidentIQ.Core.Interfaces;
using IncidentIQ.Infrastructure.AI.Plugins;

namespace IncidentIQ.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;

        public AIController(IAIService AIService)
        {
            _aiService = AIService;
        }

        [HttpGet("chat-completion")]
        public async Task<IActionResult> GetChatCompletionResponse(string prompt)
        {
            var response = await _aiService.AskAsync(prompt);
            return Ok(response);
        }
    }
}
