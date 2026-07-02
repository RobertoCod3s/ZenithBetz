using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zenith.Models;
using static System.Collections.Specialized.BitVector32;
namespace Zenith.Models
{
    public class Market
    {
        [Key]
        public int MarketId { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<Selection>? Selections { get; set; }
    }
}