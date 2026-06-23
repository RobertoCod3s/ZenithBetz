using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models
{
    public class BetTarget
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Required, StringLength(50)]
        public BetType Type { get; set; } 
    }
}