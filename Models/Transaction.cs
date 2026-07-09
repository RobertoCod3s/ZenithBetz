using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zenith.Enums;

namespace Zenith.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string TxnRef { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public DateTime TransactionDate { get; set; }

        [Required]
        public DateTime CaptureDate { get; set; } = DateTime.UtcNow;

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public TxnType Type { get; set; }

        [Required]
        public TxnDirection Direction { get; set; }

        [Required]
        public int AccountId { get; set; }

        public string? Description { get; set; }

        public Account? Account { get; set; }

        public int? BetId { get; set; }

        public bool isDeleted { get; set; } = false;
    }
}
