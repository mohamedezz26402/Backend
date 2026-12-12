using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiChatbotController : ControllerBase
{
    // GET api/AiChatbot/welcome
    [HttpGet("welcome")]
    public IActionResult Welcome()
    {
        return Ok(new
        {
            reply = "Hi! How can I help you find your dream home?"
        });
    }

    // POST api/AiChatbot/ask
    [HttpPost("ask")]
    public IActionResult Ask(AskAiDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Message))
            return BadRequest(new { message = "Message is required" });

        return Ok(new
        {
            question = dto.Message,
            reply = BuildReply(dto.Message),
            sent_At = DateTime.UtcNow
        });
    }

    // رد مبدئي لحد ما نوصل API حقيقي
    private static string BuildReply(string question)
    {
        var q = question.ToLower();

        if (q.Contains("apartment") || q.Contains("flat") || q.Contains("شقة"))
            return "I can show you apartments that match your budget. Open Properties and filter by price and location.";

        if (q.Contains("villa") || q.Contains("فيلا"))
            return "We have villas in different sizes and prices. Tell me your budget and preferred area and I will narrow it down.";

        if (q.Contains("room") || q.Contains("smart") || q.Contains("غرفة") || q.Contains("أوضة"))
            return "For smart rooms, open AI Smart Room, upload a photo of the room, pick a style and I will generate a layout.";

        if (q.Contains("price") || q.Contains("budget") || q.Contains("سعر") || q.Contains("ميزانية"))
            return "Prices are on each property card. Tell me your budget and I will list the properties within it.";

        if (q.Contains("hello") || q.Contains("hi") || q.Contains("سلام") || q.Contains("ازيك"))
            return "Hello! Tell me the city, the budget or the property type you are looking for and I will help you.";

        return "I can help you find properties, compare prices and plan smart rooms. Ask me about a city, a budget or a room style.";
    }
}

public class AskAiDto
{
    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;
}
