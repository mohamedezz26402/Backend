using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public AdminController(NevoraDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value
                    ?? User.FindFirst("User_ID")?.Value;
        return int.TryParse(value, out var id) ? id : 0;
    }

    private static double Growth(int current, int previous)
    {
        if (previous == 0) return current > 0 ? 100 : 0;
        return Math.Round((current - previous) * 100.0 / previous, 1);
    }

    // GET api/Admin/dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var userId = GetUserId();
        var isAdmin = await _context.Admins.AnyAsync(a => a.Admin_ID == userId);
        if (!isAdmin)
            return StatusCode(403, new { message = "Admins only" });

        var now = DateTime.UtcNow;
        var last30 = now.AddDays(-30);
        var prev30 = now.AddDays(-60);

        // ===== Cards =====
        var totalUsers = await _context.Users.CountAsync();
        var totalProperties = await _context.Properties.CountAsync();
        var totalBookings = await _context.Bookings.CountAsync();
        var totalAiDesigns = await _context.AiLayouts.CountAsync();

        var usersNow = await _context.Users.CountAsync(u => u.Register_Date >= last30);
        var usersPrev = await _context.Users.CountAsync(u => u.Register_Date >= prev30 && u.Register_Date < last30);

        var propsNow = await _context.Properties.CountAsync(p => p.Created_Date >= last30);
        var propsPrev = await _context.Properties.CountAsync(p => p.Created_Date >= prev30 && p.Created_Date < last30);

        var bookNow = await _context.Bookings.CountAsync(b => b.Booking_Date >= last30);
        var bookPrev = await _context.Bookings.CountAsync(b => b.Booking_Date >= prev30 && b.Booking_Date < last30);

        var aiNow = await _context.AiLayouts.CountAsync(l => l.Created_At >= last30);
        var aiPrev = await _context.AiLayouts.CountAsync(l => l.Created_At >= prev30 && l.Created_At < last30);

        // ===== User Growth (last 6 months) =====
        var registerDates = await _context.Users.Select(u => u.Register_Date).ToListAsync();
        var firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
        var userGrowth = new List<object>();
        for (int i = 5; i >= 0; i--)
        {
            var monthStart = firstOfThisMonth.AddMonths(-i);
            var monthEnd = monthStart.AddMonths(1);
            userGrowth.Add(new
            {
                month = monthStart.ToString("MMM"),
                total_Users = registerDates.Count(d => d < monthEnd)
            });
        }

        // ===== Property Types Distribution =====
        var types = await _context.Properties
            .GroupBy(p => p.Property_Type)
            .Select(g => new { type = g.Key, count = g.Count() })
            .ToListAsync();
        var propertyTypes = types
            .OrderByDescending(t => t.count)
            .Select(t => new
            {
                type = t.type,
                count = t.count,
                percentage = totalProperties == 0 ? 0 : Math.Round(t.count * 100.0 / totalProperties, 1)
            })
            .ToList();

        // ===== Recent Properties =====
        var recentProperties = await _context.Properties
            .OrderByDescending(p => p.Created_Date)
            .Take(5)
            .Select(p => new
            {
                property_ID = p.Property_ID,
                title = p.Title,
                owner_Name = p.Owner.User.Full_Name,
                location = p.Location,
                price = p.Price,
                status = p.Status
            })
            .ToListAsync();

        // ===== Recent Activities =====
        var newProps = await _context.Properties
            .OrderByDescending(p => p.Created_Date).Take(5)
            .Select(p => new { text = p.Owner.User.Full_Name + " added a new property", date = p.Created_Date })
            .ToListAsync();

        var newBookings = await _context.Bookings
            .OrderByDescending(b => b.Booking_Date).Take(5)
            .Select(b => new { text = b.Customer.User.Full_Name + " booked a visit", date = b.Booking_Date })
            .ToListAsync();

        var newUsers = await _context.Users
            .OrderByDescending(u => u.Register_Date).Take(5)
            .Select(u => new { text = "New user registered", date = u.Register_Date })
            .ToListAsync();

        var newLayouts = await _context.AiLayouts
            .OrderByDescending(l => l.Created_At).Take(5)
            .Select(l => new { text = "AI generated a new room layout", date = l.Created_At })
            .ToListAsync();

        var recentActivities = newProps.Concat(newBookings).Concat(newUsers).Concat(newLayouts)
            .OrderByDescending(a => a.date)
            .Take(5)
            .ToList();

        return Ok(new
        {
            cards = new
            {
                total_Users = new { value = totalUsers, growth_Percent = Growth(usersNow, usersPrev) },
                total_Properties = new { value = totalProperties, growth_Percent = Growth(propsNow, propsPrev) },
                total_Bookings = new { value = totalBookings, growth_Percent = Growth(bookNow, bookPrev) },
                ai_Designs = new { value = totalAiDesigns, growth_Percent = Growth(aiNow, aiPrev) }
            },
            user_Growth = userGrowth,
            property_Types = propertyTypes,
            recent_Properties = recentProperties,
            recent_Activities = recentActivities
        });
    }
}
