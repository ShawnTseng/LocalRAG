using Microsoft.AspNetCore.Mvc;
using LocalRAG.Application.Interfaces;

namespace LocalRAG.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IAIService _aiService;

        public ChatController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("hello")]
        public async Task<IActionResult> Hello()
        {
            var response = await _aiService.ChatAsync("Say 'Hello from RAG' and nothing else.");
            return Ok(new { Response = response });
        }

        [HttpPost("embed")]
        public async Task<IActionResult> Embed([FromBody] string text)
        {
            var vector = await _aiService.GenerateEmbeddingAsync(text);
            return Ok(new 
            { 
                Dimensions = vector.Length,
                VectorSnippet = vector.Take(5)
            });
        }
    }
}