using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class CreateBetDto
    {
        public int AccountId { get; set; }

        public string BetType { get; set; } = string.Empty;

        public decimal Stake { get; set; }

        public int? EventId { get; set; }

        public int? MarketId { get; set; }

        public int? SelectionId { get; set; }

        // UI Lists
        public ICollection<Event> Events { get; set; } = new List<Event>();

        public ICollection<Market> Markets { get; set; } = new List<Market>();

        public ICollection<Selection> Selections { get; set; } = new List<Selection>();

        //If Lotto
        public List<int>? SelectedNumbers { get; set; }
        public Result? result { get; set; }
        
    }
}
