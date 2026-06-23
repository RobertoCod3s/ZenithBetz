using Zenith.Models.Dto;

namespace Zenith.Models.View
{
    public class AccountDetailsView
    {
        public AccountDto? Account { get; set; }

        public AccountBalanceView? Balance { get; set; }

        public List<TxnDto> Transactions { get; set; } = new();

        public List<BetView> Bets { get; set; } = new();
    }

}
