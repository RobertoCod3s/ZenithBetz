using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zenith.Models
{
    public class SportEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [Required, MaxLength(50)]
        public string SportType { get; set; } = string.Empty;

        [Required]
        public required string TeamA { get; set; }

        [Required]
        public required string TeamB { get; set; }

    }
}
