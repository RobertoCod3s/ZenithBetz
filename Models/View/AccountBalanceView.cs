namespace Zenith.Models.View
{
    public class AccountBalanceView
    {
        public int AccountId { get; set; }

        public decimal TotalCredits { get; set; }

        public decimal TotalDebits { get; set; }

        public decimal Balance { get; set; }
    }
    
}
