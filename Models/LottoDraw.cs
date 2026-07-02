using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zenith.Models
{
    public class LottoDraw
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required, MaxLength(50)]
        public required string WinningNumbers { get; set; }
    }
}