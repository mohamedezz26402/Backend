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
public class FavoritesController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public FavoritesController(NevoraDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    // GET api/Favorites
    [HttpGet]
    public async Task<IActionResult> GetMyFavorites()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var favorites = await _context.Favorites
            .Where(f => f.Customer_ID == userId)
            .OrderByDescending(f => f.Date_Added)
            .Select(f => new
            {
                f.Favorite_ID,
                f.Property_ID,
                f.Property.Title,
                f.Property.Price,
                f.Property.Location,
                f.Property.Bedrooms,
                f.Property.Bathrooms,
                f.Property.Area,
                f.Date_Added
            })
            .ToListAsync();

        return Ok(new { count = favorites.Count, items = favorites });
    }

    // POST api/Favorites/5
    [HttpPost("{propertyId}")]
    public async Task<IActionResult> AddFavorite(int propertyId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isCustomer = await _context.Customers.AnyAsync(c => c.Customer_ID == userId);
        if (!isCustomer) return Forbid();

        var propertyExists = await _context.Properties.AnyAsync(p => p.Property_ID == propertyId);
        if (!propertyExists) return NotFound(new { message = "Property not found" });

        var exists = await _context.Favorites
            .AnyAsync(f => f.Customer_ID == userId && f.Property_ID == propertyId);
        if (exists) return Conflict(new { message = "Already in favorites" });

        _context.Favorites.Add(new Favorite
        {
            Customer_ID = userId.Value,
            Property_ID = propertyId
        });
        await _context.SaveChangesAsync();

        return Ok(new { message = "Added to favorites" });
    }

    // DELETE api/Favorites/5
    [HttpDelete("{propertyId}")]
    public async Task<IActionResult> RemoveFavorite(int propertyId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.Customer_ID == userId && f.Property_ID == propertyId);
        if (favorite == null) return NotFound(new { message = "Not in favorites" });

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Removed from favorites" });
    }
}