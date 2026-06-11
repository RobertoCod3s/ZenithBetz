using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.Dto
{
    public class LoginDto
    {
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [Required, MaxLength(100)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
