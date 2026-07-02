using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zenith.Models
{
    public class Selection
    {
        [Key]
        public int SelectionId { get; set; }

        [Required]
        public int MarketId { get; set; }

        [ForeignKey(nameof(MarketId))]
        public Market? Market { get; set; }

        [Required, MaxLength(150)]
        public string? Name { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Odds { get; set; }
    }

}
