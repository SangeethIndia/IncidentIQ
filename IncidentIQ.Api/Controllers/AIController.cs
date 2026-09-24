using Microsoft.AspNetCore.Mvc;
using IncidentIQ.Core.Interfaces;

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
        public async Task<IActionResult> GetChatCompletionResponse(string conversationId, string prompt)
        {
            var response = await _aiService.AskAsync(conversationId, prompt);
            return Ok(response);
        }
    }
}
