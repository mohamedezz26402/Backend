using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OwnerController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public OwnerController(NevoraDbContext context)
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

    private static double Growth(decimal current, decimal previous)
    {
        if (previous == 0) return current > 0 ? 100 : 0;
        return Math.Round((double)((current - previous) * 100 / previous), 1);
    }

    // GET api/Owner/dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var userId = GetUserId();
        var isOwner = await _context.Owners.AnyAsync(o => o.Owner_ID == userId);
        if (!isOwner)
            return StatusCode(403, new { message = "Owners only" });

        var now = DateTime.UtcNow;
        var firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
        var firstOfLastMonth = firstOfThisMonth.AddMonths(-1);

        var myProperties = _context.Properties.Where(p => p.Owner_ID == userId);
        var myBookings = _context.Bookings.Where(b => b.Owner_ID == userId);
        var myPayments = _context.Payments.Where(p => p.Owner_ID == userId && p.Status != "Failed");

        // ===== الكروت =====
        var totalProperties = await myProperties.CountAsync();
        var addedThisMonth = await myProperties.CountAsync(p => p.Created_Date >= firstOfThisMonth);

        var activeBookings = await myBookings
            .CountAsync(b => b.Status == "Pending" || b.Status == "Confirmed");

        var weekStart = now.Date.AddDays(-(int)now.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);
        var startingThisWeek = await myBookings.CountAsync(b =>
            b.Visit_Date >= weekStart && b.Visit_Date < weekEnd &&
            (b.Status == "Pending" || b.Status == "Confirmed"));

        var totalEarnings = await myPayments.SumAsync(p => (decimal?)p.Amount) ?? 0;
        var earningsThisMonth = await myPayments
            .Where(p => p.Payment_Date >= firstOfThisMonth)
            .SumAsync(p => (decimal?)p.Amount) ?? 0;
        var earningsLastMonth = await myPayments
            .Where(p => p.Payment_Date >= firstOfLastMonth && p.Payment_Date < firstOfThisMonth)
            .SumAsync(p => (decimal?)p.Amount) ?? 0;

        // ===== Earnings Trend (آخر 6 شهور) =====
        var payments = await myPayments
            .Select(p => new { p.Payment_Date, p.Amount })
            .ToListAsync();

        var earningsTrend = new List<object>();
        for (int i = 5; i >= 0; i--)
        {
            var monthStart = firstOfThisMonth.AddMonths(-i);
            var monthEnd = monthStart.AddMonths(1);
            earningsTrend.Add(new
            {
                month = monthStart.ToString("MMM"),
                total_Earnings = payments
                    .Where(p => p.Payment_Date >= monthStart && p.Payment_Date < monthEnd)
                    .Sum(p => p.Amount)
            });
        }

        // ===== Booking Funnel =====
        var initiated = await myBookings.CountAsync();
        var confirmed = await myBookings.CountAsync(b => b.Status == "Confirmed");
        var completed = await myBookings.CountAsync(b => b.Status == "Completed");

        var funnel = new List<object>
        {
            new { stage = "Initiated", count = initiated },
            new { stage = "Confirmed", count = confirmed },
            new { stage = "Completed", count = completed }
        };

        // ===== Property Locations =====
        var locationGroups = await myProperties
            .GroupBy(p => p.Location)
            .Select(g => new { location = g.Key, count = g.Count() })
            .ToListAsync();

        var propertyLocations = locationGroups
            .OrderByDescending(g => g.count)
            .Select(g => new
            {
                g.location,
                g.count,
                percentage = totalProperties == 0 ? 0 : Math.Round(g.count * 100.0 / totalProperties, 1)
            })
            .ToList();

        // ===== Views vs Bookings =====
        // عدد الحجوزات حقيقي، والـ views بترجع 0 لحد ما نضيف عمود Views في Property
        var viewsVsBookings = await myProperties
            .OrderByDescending(p => p.Created_Date)
            .Take(10)
            .Select(p => new
            {
                property_ID = p.Property_ID,
                property_Title = p.Title,
                views = 0,
                bookings = _context.Bookings.Count(b => b.Property_ID == p.Property_ID)
            })
            .ToListAsync();

        // ===== Top Booking Channels =====
        // مفيش عمود Source في Booking، فكل الحجوزات بتتحسب Website لحد ما نضيفه
        var allBookings = await myBookings.CountAsync();
        var topChannels = new List<object>
        {
            new { channel = "Website", count = allBookings, percentage = allBookings == 0 ? 0.0 : 100.0 },
            new { channel = "Bookings", count = 0, percentage = 0.0 },
            new { channel = "Direct", count = 0, percentage = 0.0 }
        };

        // ===== Recent Activity =====
        var recentActivity = await myBookings
            .OrderByDescending(b => b.Visit_Date)
            .Take(5)
            .Select(b => new
            {
                b.Booking_ID,
                property_Title = b.Property.Title,
                customer_Name = b.Customer.User.Full_Name,
                b.Visit_Date,
                b.Status
            })
            .ToListAsync();

        return Ok(new
        {
            cards = new
            {
                total_Properties = new { value = totalProperties, added_This_Month = addedThisMonth },
                active_Bookings = new { value = activeBookings, starting_This_Week = startingThisWeek },
                total_Earnings = new { value = totalEarnings, growth_Percent = Growth(earningsThisMonth, earningsLastMonth) }
            },
            earnings_Trend = earningsTrend,
            booking_Funnel = funnel,
            property_Locations = propertyLocations,
            views_vs_Bookings = viewsVsBookings,
            top_Channels = topChannels,
            recent_Activity = recentActivity
        });
    }
}
