using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class CreateTxnDto
    {
        [Required]
        public int AccountId { get; set; }

        [Required]
        public string TxnRef { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public TxnType Type { get; set; }

        public string? Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        // Option Link To Bet If Stake Or Payout
        public int? BetId { get; set; }
        public Bet? Bet { get; set; }
    }
}
