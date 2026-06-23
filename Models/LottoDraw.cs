using System.ComponentModel.DataAnnotations;

namespace Zenith.Models
{
    public class LottoDraw
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TargetId { get; set; }
        public BetTarget? Target { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public DateTime DrawDate { get; set; }

        [Required]
        public required string WinningNumbers { get; set; }
    }
}