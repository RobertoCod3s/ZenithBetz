using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class EditBetDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int AccountId { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal Stake { get; set; }

        // Read-only display values
        public string? EventName { get; set; }

        public string? MarketName { get; set; }

        public string? SelectionName { get; set; }

        public decimal Odds { get; set; }

        public Result Result { get; set; }

        public DateTime DateCreated { get; set; }

        public decimal? PayoutAmount { get; set; }
    }
}