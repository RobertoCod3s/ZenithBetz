using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zenith.Enums;

namespace Zenith.Models
{
    public class Bet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey(nameof(SelectionId))]
        public Event? Event { get; set; }

        [Required]
        public int MarketId { get; set; }

        [ForeignKey(nameof(SelectionId))]
        public Market? Market { get; set; }

        [Required]
        public int SelectionId { get; set; }

        [ForeignKey(nameof(SelectionId))]
        public Selection? Selection { get; set; }


        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Stake { get; set; }

        [Required, Column(TypeName = "decimal(8,4)")]
        public decimal Odds { get; set; }

        [Required]
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime? DateResolved { get; set; }

        [Required]
        public Result Result { get; set; } = Result.Pending;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PayoutAmount { get; set; }

        [Required]
        public int AccountId { get; set; }
        public Account? Account { get; set; }


        public ICollection<Transaction>? Transactions { get; set; }
    }
}
