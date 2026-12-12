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
public class PaymentsController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public PaymentsController(NevoraDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    private static readonly int[] AllowedInstallments = { 1, 12, 18, 24 };

    // POST api/Payments
    [HttpPost]
    public async Task<IActionResult> CreatePayment(CreatePaymentDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isCustomer = await _context.Customers.AnyAsync(c => c.Customer_ID == userId);
        if (!isCustomer) return Forbid();

        if (!AllowedInstallments.Contains(dto.Installment_Count))
            return BadRequest(new { message = "Installment_Count must be 1, 12, 18 or 24" });

        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Property_ID == dto.Property_ID);
        if (property == null)
            return NotFound(new { message = "Property not found" });

        var alreadyPaid = await _context.Payments
            .AnyAsync(p => p.Property_ID == property.Property_ID
                        && p.Customer_ID == userId
                        && p.Status != "Failed");
        if (alreadyPaid)
            return Conflict(new { message = "A payment already exists for this property" });

        var installmentAmount = Math.Round((decimal)property.Price / dto.Installment_Count, 2);

        var payment = new Payment
        {
            Amount = installmentAmount,
            Payment_Method = dto.Payment_Method,
            Status = "Pending",
            Transaction_ID = "TMP-" + Guid.NewGuid().ToString("N"),
            Property_ID = property.Property_ID,
            Booking_ID = null,
            Customer_ID = userId.Value,
            Owner_ID = property.Owner_ID,
            Installment_Count = dto.Installment_Count,
            Installment_Number = 1,
            Payment_Date = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Payment created",
            payment_ID = payment.Payment_ID,
            amount = payment.Amount,
            installment_Count = payment.Installment_Count,
            status = payment.Status
        });
    }

    // GET api/Payments/my
    [HttpGet("my")]
    public async Task<IActionResult> GetMyPayments()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var items = await _context.Payments
            .Where(p => p.Customer_ID == userId)
            .OrderByDescending(p => p.Payment_Date)
            .Select(p => new
            {
                p.Payment_ID,
                p.Property_ID,
                property_Title = p.Property.Title,
                p.Amount,
                p.Payment_Method,
                p.Status,
                p.Installment_Count,
                p.Installment_Number,
                p.Payment_Date
            })
            .ToListAsync();

        return Ok(new { count = items.Count, items });
    }
}

public class CreatePaymentDto
{
    [Required]
    public int Property_ID { get; set; }

    [Required]
    public string Payment_Method { get; set; } = string.Empty;

    public int Installment_Count { get; set; } = 1;
}