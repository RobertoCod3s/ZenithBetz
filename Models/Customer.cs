using System.ComponentModel.DataAnnotations;
namespace Zenith.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required, StringLength(13, MinimumLength = 13), RegularExpression(@"^\d{13}$", ErrorMessage = "ID Number must be exactly 13 digits")]
        public string? IDNumber { get; set; }

        [Required, StringLength(50)]
        public string? FirstName { get; set; }

        [Required, StringLength(50)]
        public string? LastName { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}