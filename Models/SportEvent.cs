using System.ComponentModel.DataAnnotations;

namespace Zenith.Models
{
    public class SportEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TargetId { get; set; }
        public BetTarget? Target { get; set; }

        [Required]
        public required string TeamA { get; set; }

        [Required]
        public required string TeamB { get; set; }

        [Required]
        public DateTime EventDate { get; set; }
    }
}
