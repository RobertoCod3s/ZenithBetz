using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models
{
    public class ApplicationUser: IdentityUser
    {
        [Required, StringLength(13, MinimumLength = 13), RegularExpression(@"^\d{13}$", ErrorMessage = "ID Number must be exactly 13 digits")]
        public string IDNumber { get; set; } = "";

        public TitleType Title { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = "";

        [Required, MaxLength(50)]
        public string Surname { get; set; } = "";

        [MaxLength(15)]
        public override string?  PhoneNumber { get; set; }

        [Required, MaxLength(100)]
        public string Address { get; set; } = "";

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime? DateUpdated { get; set; } = null;

        public List<Account>? Accounts { get; set; } = null;
    }
}
