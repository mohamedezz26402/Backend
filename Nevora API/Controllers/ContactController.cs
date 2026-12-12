using Microsoft.AspNetCore.Mvc;
using Nevora_API.Data;
using Nevora_API.DTOs;
using Nevora_API.Models;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public ContactController(NevoraDbContext context)
    {
        _context = context;
    }

    // POST api/contact
    [HttpPost]
    public async Task<IActionResult> Send(CreateContactDto dto)
    {
        var message = new ContactMessage
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Message = dto.Message
        };

        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Your message has been sent" });
    }
}