using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;

namespace Nevora_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly NevoraDbContext _context;

    public ProfileController(NevoraDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    // GET api/Profile
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var user = await _context.Users
            .Include(u => u.Customer)
            .Include(u => u.Owner)
            .Include(u => u.Admin)
            .FirstOrDefaultAsync(u => u.User_ID == userId);
        if (user == null) return NotFound(new { message = "User not found" });

        var role = user.Admin != null ? "Admin"
                 : user.Owner != null ? "Owner"
                 : "Customer";

        var parts = user.Full_Name.Split(' ', 2);

        var dto = new ProfileDto
        {
            User_ID = user.User_ID,
            Full_Name = user.Full_Name,
            First_Name = parts[0],
            Last_Name = parts.Length > 1 ? parts[1] : string.Empty,
            Email = user.Email,
            Phone = user.Phone,
            City = user.Customer?.City,
            Address = user.Customer?.Address,
            Profile_Pic = user.Customer?.Profile_Pic,
            Account_Type = role
        };

        return Ok(dto);
    }

    // PUT api/Profile
    [HttpPut]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var user = await _context.Users
            .Include(u => u.Customer)
            .FirstOrDefaultAsync(u => u.User_ID == userId);
        if (user == null) return NotFound(new { message = "User not found" });

        var emailTaken = await _context.Users
            .AnyAsync(u => u.Email == dto.Email && u.User_ID != userId);
        if (emailTaken) return Conflict(new { message = "Email already in use" });

        user.Full_Name = (dto.First_Name + " " + dto.Last_Name).Trim();
        user.Email = dto.Email;
        user.Phone = dto.Phone;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }

        if (user.Customer != null)
        {
            if (dto.City != null) user.Customer.City = dto.City;
            if (dto.Address != null) user.Customer.Address = dto.Address;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Profile updated" });
    }
}

public class ProfileDto
{
    public int User_ID { get; set; }
    public string Full_Name { get; set; } = string.Empty;
    public string First_Name { get; set; } = string.Empty;
    public string Last_Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Address { get; set; }
    public string? Profile_Pic { get; set; }
    public string Account_Type { get; set; } = string.Empty;
}

public class UpdateProfileDto : IValidatableObject
{
    [Required]
    public string First_Name { get; set; } = string.Empty;

    [Required]
    public string Last_Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Egyptian phone number")]
    public string Phone { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Address { get; set; }

    public string? Password { get; set; }
    public string? Confirm_Password { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Password))
        {
            if (Password.Length < 8 ||
                !Password.Any(char.IsLetter) ||
                !Password.Any(char.IsDigit))
            {
                yield return new ValidationResult(
                    "Password must be 8+ characters with letters and numbers",
                    new[] { nameof(Password) });
            }

            if (Password != Confirm_Password)
            {
                yield return new ValidationResult(
                    "Passwords do not match",
                    new[] { nameof(Confirm_Password) });
            }
        }
    }
}