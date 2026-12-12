using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;
using Nevora_API.Models;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public MessagesController(NevoraDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    // POST api/Messages
    [HttpPost]
    public async Task<IActionResult> Send(SendMessageDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        if (dto.To_User_ID == userId)
            return BadRequest(new { message = "You cannot message yourself" });

        if (string.IsNullOrWhiteSpace(dto.Message_Text))
            return BadRequest(new { message = "Message text is required" });

        var receiverExists = await _context.Users.AnyAsync(u => u.User_ID == dto.To_User_ID);
        if (!receiverExists)
            return NotFound(new { message = "Receiver not found" });

        if (dto.Property_ID != null)
        {
            var propertyExists = await _context.Properties.AnyAsync(p => p.Property_ID == dto.Property_ID);
            if (!propertyExists)
                return NotFound(new { message = "Property not found" });
        }

        var message = new Message
        {
            From_User_ID = userId.Value,
            To_User_ID = dto.To_User_ID,
            Message_Text = dto.Message_Text.Trim(),
            Property_ID = dto.Property_ID,
            Send_Date = DateTime.UtcNow,
            Is_Read = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Message sent", message_ID = message.Message_ID });
    }

    // GET api/Messages/with/{otherUserId}
    [HttpGet("with/{otherUserId}")]
    public async Task<IActionResult> GetConversation(int otherUserId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var items = await _context.Messages
            .Where(m => (m.From_User_ID == userId && m.To_User_ID == otherUserId)
                     || (m.From_User_ID == otherUserId && m.To_User_ID == userId))
            .OrderBy(m => m.Send_Date)
            .Select(m => new
            {
                m.Message_ID,
                m.From_User_ID,
                m.To_User_ID,
                m.Message_Text,
                m.Send_Date,
                m.Is_Read,
                m.Property_ID,
                is_Mine = m.From_User_ID == userId
            })
            .ToListAsync();

        return Ok(new { count = items.Count, items });
    }

    // GET api/Messages/conversations
    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var all = await _context.Messages
            .Where(m => m.From_User_ID == userId || m.To_User_ID == userId)
            .Include(m => m.FromUser)
            .Include(m => m.ToUser)
            .OrderByDescending(m => m.Send_Date)
            .ToListAsync();
        var items = all
            .GroupBy(m => m.From_User_ID == userId ? m.To_User_ID : m.From_User_ID)
            .Select(g =>
            {
                var last = g.First();
                var other = last.From_User_ID == userId ? last.ToUser : last.FromUser;
                return new
                {
                    other_User_ID = g.Key,
                    other_Name = other.Full_Name,
                    last_Message = last.Message_Text,
                    last_Date = last.Send_Date,
                    unread_Count = g.Count(m => m.To_User_ID == userId && !m.Is_Read)
                };
            })
            .ToList();

        return Ok(new { count = items.Count, items });
    }

    // PUT api/Messages/read/{otherUserId}
    [HttpPut("read/{otherUserId}")]
    public async Task<IActionResult> MarkAsRead(int otherUserId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var unread = await _context.Messages
            .Where(m => m.From_User_ID == otherUserId && m.To_User_ID == userId && !m.Is_Read)
            .ToListAsync();

        foreach (var m in unread)
            m.Is_Read = true;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Messages marked as read", updated = unread.Count });
    }
}

public class SendMessageDto
{
    [Required]
    public int To_User_ID { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Message_Text { get; set; } = string.Empty;

    public int? Property_ID { get; set; }
}