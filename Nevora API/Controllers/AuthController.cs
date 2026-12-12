using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nevora_API.Data;
using Nevora_API.DTOs;
using Nevora_API.Models;
using Nevora_API.Services;

namespace Nevora_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly NevoraDbContext _context;
        private readonly TokenService _tokenService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(NevoraDbContext context, TokenService tokenService, ILogger<AuthController> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto.Role != "Customer" && dto.Role != "Owner")
                return BadRequest(new { message = "Role must be Customer or Owner" });

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email already registered" });

            var user = new User
            {
                Full_Name = dto.First_Name + " " + dto.Last_Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            if (dto.Role == "Owner")
                user.Owner = new Owner { Contact = dto.Phone };
            else
                user.Customer = new Customer();

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var (token, expires) = _tokenService.CreateToken(user.User_ID, user.Email, dto.Role);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Expires = expires,
                User_ID = user.User_ID,
                Full_Name = user.Full_Name,
                Role = dto.Role
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Admin)
                .Include(u => u.Owner)
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized(new { message = "Invalid email or password" });

            string role = user.Admin != null ? "Admin"
                        : user.Owner != null ? "Owner"
                        : "Customer";

            var (token, expires) = _tokenService.CreateToken(user.User_ID, user.Email, role);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Expires = expires,
                User_ID = user.User_ID,
                Full_Name = user.Full_Name,
                Role = role
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user != null)
            {
                var code = RandomNumberGenerator.GetInt32(1000, 10000).ToString();
                user.Reset_Code = code;
                user.Reset_Code_Expiry = DateTime.UtcNow.AddMinutes(10);
                await _context.SaveChangesAsync();

                // مؤقتاً: الكود بيظهر في الـ Console بدل الإيميل
                _logger.LogWarning("Reset code for {Email}: {Code}", user.Email, code);
            }

            return Ok(new { message = "If the email exists, a code was sent" });
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || user.Reset_Code != dto.Code
                || user.Reset_Code_Expiry == null || user.Reset_Code_Expiry < DateTime.UtcNow)
                return BadRequest(new { message = "Invalid or expired code" });

            return Ok(new { message = "Code is valid" });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || user.Reset_Code != dto.Code
                || user.Reset_Code_Expiry == null || user.Reset_Code_Expiry < DateTime.UtcNow)
                return BadRequest(new { message = "Invalid or expired code" });

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.New_Password);
            user.Reset_Code = null;
            user.Reset_Code_Expiry = null;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password reset successfully" });
        }
    }
}