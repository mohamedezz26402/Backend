using System.ComponentModel.DataAnnotations;

namespace Nevora_API.DTOs
{
    public class RegisterDto
    {
        [Required, MaxLength(50)]
        public string First_Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Last_Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Phone must be a valid Egyptian number (11 digits)")]
        public string Phone { get; set; } = string.Empty;

        [Required, MinLength(8), MaxLength(100)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password must contain letters and numbers")]
        public string Password { get; set; } = string.Empty;

        [Required, Compare("Password", ErrorMessage = "Passwords do not match")]
        public string Confirm_Password { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Customer|Owner)$", ErrorMessage = "Role must be Customer or Owner")]
        public string Role { get; set; } = "Customer"; // Customer or Owner
    }
}