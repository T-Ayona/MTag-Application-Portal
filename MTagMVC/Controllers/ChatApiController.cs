using Microsoft.AspNetCore.Mvc;
using MTagMVC.Services;

namespace MTagMVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatApiController : ControllerBase
    {
        private readonly ChatbotService _chatbot;
        public ChatApiController(ChatbotService chatbot) { _chatbot = chatbot; }

        [HttpPost("ask")]
        public IActionResult Ask([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
                return BadRequest(new { response = "Please type a message." });

            string response = _chatbot.GetResponse(request.Message);
            return Ok(new { response });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = "";
    }
}