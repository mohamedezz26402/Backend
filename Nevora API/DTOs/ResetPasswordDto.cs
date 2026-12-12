using System.ComponentModel.DataAnnotations;

namespace Nevora_API.DTOs
{
    public class ResetPasswordDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(4, MinimumLength = 4)]
        public string Code { get; set; } = string.Empty;

        [Required, MinLength(8)]
        [RegularExpression(@"^(?=.*\d)(?=.*[^\w\s]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters and contain numbers and symbols")]
        public string New_Password { get; set; } = string.Empty;

        [Required, Compare("New_Password")]
        public string Confirm_New_Password { get; set; } = string.Empty;
    }
}