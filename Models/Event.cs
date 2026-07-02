using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Zenith.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // "Sport" | "Lotto"

        [Required]
        public DateTime EventDate { get; set; }

        public DateTime? ResultDate { get; set; }

        // Navigation
        public ICollection<Market>? Markets { get; set; }
    }
}