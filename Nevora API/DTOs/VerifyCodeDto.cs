using System.ComponentModel.DataAnnotations;

namespace Nevora_API.DTOs
{
    public class VerifyCodeDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(4, MinimumLength = 4)]
        public string Code { get; set; } = string.Empty;
    }
}