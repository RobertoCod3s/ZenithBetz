using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.Dto
{
    public class CreateBetDto
    {
        [Required]
        public int AccountId { get; set; }

        [Required]
        public decimal Stake { get; set; }

        [Required]
        public decimal Odds { get; set; }

        [Required]
        public int TargetId { get; set; }
    }
}
