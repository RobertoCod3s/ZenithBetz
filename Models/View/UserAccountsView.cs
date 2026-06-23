using Zenith.Models.Dto;

namespace Zenith.Models.View
{
    public class UserAccountsView
    {
        public required UserDto User { get; set; }

        public List<AccountDto>? Accounts { get; set; }
        
    }
}
