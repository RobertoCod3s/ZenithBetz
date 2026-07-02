    using Zenith.Enums;

    namespace Zenith.Models.View
    {
        public class BetView
        {
            public int Id { get; set; }
            public int AccountId { get; set; }
            public string? EventName { get; set; }
            public DateTime? EventDate { get; set; }
            public string? MarketName { get; set; }
            public string? SelectionOption { get; set; }

            public BetType Type { get; set; }

            // Rest Of Bet Details
            public decimal Stake { get; set; }

            public decimal Odds { get; set; }

            public Result Result { get; set; }

            public decimal? PayoutAmount { get; set; }

            public DateTime DateCreated { get; set; }

            public DateTime? DateResolved { get; set; }
            public DateTime? ResultDate { get; set; }

       
        }
    }
