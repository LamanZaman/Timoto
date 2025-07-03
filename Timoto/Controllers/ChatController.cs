using Microsoft.AspNetCore.Mvc;
using Timoto.Services;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly HuggingFaceService _chatService;

    public ChatController(HuggingFaceService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ChatRequest request)
    {
        try
        {
            var reply = await _chatService.AskAsync(request.Message);
            return Ok(new { reply });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { reply = "Error: " + ex.Message });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; }
    }
}
