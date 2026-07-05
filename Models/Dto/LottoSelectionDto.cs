namespace Zenith.Models.Dto
{
    public class LottoSelectionDto
    {
        public int? MarketId { get; set; }

        public int? SelectionId { get; set; }

        public string? Name { get; set; }

        public decimal Odds { get; set; }
    }
}
