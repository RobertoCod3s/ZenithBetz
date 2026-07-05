using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class BetDetailsDto
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        public string? EventName { get; set; }

        public string? MarketName { get; set; }

        public string? SelectionName { get; set; }

        public decimal Stake { get; set; }

        public decimal Odds { get; set; }

        public Result Result { get; set; }

        public decimal? PayoutAmount { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateResolved { get; set; }
    }
}