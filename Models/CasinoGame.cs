using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zenith.Models
{
    public class CasinoGame
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TargetId { get; set; }
        public BetTarget? Target { get; set; }

        [Required]
        public string? Name { get; set; }


        [Column(TypeName = "decimal(5,4)"), Range(0, 1)]

        public decimal HouseEdge { get; set; }
    }
}