using Zenith.Models.Dto;

namespace Zenith.Models
{
    public class UserAccountsView
    {
        public required UserDto User { get; set; }

        public List<AccountDto>? Accounts { get; set; }
        
    }
}
