using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Chatbot.Models;

namespace Chatbot.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly GroqService service;
        public ChatController(GroqService service)
        {
            this.service = service;
        }
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var answer = await service.AskGroq(request.Question);
            return Ok(new { answer });
        }
        public class ChatRequest
        {
            public string Question { get; set; } = "";
        }

    }
}
