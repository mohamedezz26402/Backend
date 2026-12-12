using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;
using Nevora_API.DTOs;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public PropertiesController(NevoraDbContext context)
    {
        _context = context;
    }

    // GET api/properties?location=&type=&listingType=&minPrice=&maxPrice=&bedrooms=&latest=6
    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? location, string? type, string? listingType,
        decimal? minPrice, decimal? maxPrice, int? bedrooms, int? latest)
    {
        var query = _context.Properties.AsQueryable();

        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(p => p.Location.Contains(location));
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(p => p.Property_Type == type);
        if (!string.IsNullOrWhiteSpace(listingType))
            query = query.Where(p => p.Listing_Type == listingType);
        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);
        if (bedrooms.HasValue)
            query = query.Where(p => p.Bedrooms == bedrooms.Value);

        query = query.OrderByDescending(p => p.Created_Date);

        if (latest.HasValue)
            query = query.Take(latest.Value);

        var result = await query.Select(p => new PropertyListDto
        {
            Property_ID = p.Property_ID,
            Title = p.Title,
            Location = p.Location,
            Property_Type = p.Property_Type,
            Listing_Type = p.Listing_Type,
            Price = p.Price,
            Area = p.Area,
            Bedrooms = p.Bedrooms,
            Bathrooms = p.Bathrooms,
            Status = p.Status,
            Main_Image_URL = p.Images.Where(i => i.Is_Main).Select(i => i.Image_URL).FirstOrDefault()
        }).ToListAsync();

        return Ok(result);
    }
    // GET api/properties/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var property = await _context.Properties
            .Where(p => p.Property_ID == id)
            .Select(p => new PropertyDetailsDto
            {
                Property_ID = p.Property_ID,
                Title = p.Title,
                Description = p.Description,
                Location = p.Location,
                Property_Type = p.Property_Type,
                Listing_Type = p.Listing_Type,
                Price = p.Price,
                Area = p.Area,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Year_Built = p.Year_Built,
                Status = p.Status,
                Owner_ID = p.Owner_ID,
                Images = p.Images.Select(i => i.Image_URL).ToList()
            })
            .FirstOrDefaultAsync();

        if (property == null)
            return NotFound(new { message = "Property not found" });

        return Ok(property);
    }
}
