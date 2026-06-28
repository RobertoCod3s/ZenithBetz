using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class TxnDto
    {
        public int Id { get; set; }

        public string? TxnRef { get; set; }

        public DateTime TxnDate { get; set; }

        public decimal Amount { get; set; }

        public TxnType Type { get; set; }

        public TxnDirection Direction { get; set; }
        public string? Description { get; set; }

        public int AccountId { get; set; }

        
    }
}
