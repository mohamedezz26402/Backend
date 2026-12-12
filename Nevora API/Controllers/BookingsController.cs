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
public class BookingsController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public BookingsController(NevoraDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    // POST api/Bookings
    [HttpPost]
    public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isCustomer = await _context.Customers.AnyAsync(c => c.Customer_ID == userId);
        if (!isCustomer) return Forbid();

        if (dto.Visit_Date <= DateTime.Now)
            return BadRequest(new { message = "Visit date must be in the future" });

        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Property_ID == dto.Property_ID);
        if (property == null) return NotFound(new { message = "Property not found" });

        var slotTaken = await _context.Bookings.AnyAsync(b =>
            b.Property_ID == dto.Property_ID &&
            b.Visit_Date == dto.Visit_Date &&
            b.Status != "Cancelled");
        if (slotTaken)
            return Conflict(new { message = "This time slot is already booked" });

        var booking = new Booking
        {
            Customer_ID = userId.Value,
            Property_ID = property.Property_ID,
            Owner_ID = property.Owner_ID,
            Visit_Date = dto.Visit_Date,
            Notes = dto.Notes,
            Status = "Pending"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Booking request sent",
            booking.Booking_ID,
            booking.Status
        });
    }

    // GET api/Bookings/my
    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var bookings = await _context.Bookings
            .Where(b => b.Customer_ID == userId)
            .OrderByDescending(b => b.Visit_Date)
            .Select(b => new BookingDto
            {
                Booking_ID = b.Booking_ID,
                Property_ID = b.Property_ID,
                Property_Title = b.Property.Title,
                Property_Location = b.Property.Location,
                Visit_Date = b.Visit_Date,
                Status = b.Status,
                Notes = b.Notes
            })
            .ToListAsync();

        return Ok(new { count = bookings.Count, items = bookings });
    }

    // PUT api/Bookings/5/cancel
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Booking_ID == id && b.Customer_ID == userId);
        if (booking == null) return NotFound(new { message = "Booking not found" });

        if (booking.Status == "Completed" || booking.Status == "Cancelled")
            return BadRequest(new { message = "This booking can not be cancelled" });

        booking.Status = "Cancelled";
        await _context.SaveChangesAsync();

        return Ok(new { message = "Booking cancelled" });
    }
}

public class CreateBookingDto
{
    [Required]
    public int Property_ID { get; set; }

    [Required]
    public DateTime Visit_Date { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}