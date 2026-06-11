using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Zenith.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        [Required]
        public DateTime CaptureDate { get; set; } = DateTime.UtcNow;

        [Required, Range(0.01, double.MaxValue), Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required, RegularExpression("Debit|Credit", ErrorMessage = "Must be Debit or Credit")]
        public string? Type { get; set; }

        [Required]
        public int AccountId { get; set; }

        public Account? Account { get; set; }
    }
}
