using Microsoft.AspNetCore.Identity;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;

namespace Zenith.Services.Interfaces
{
    public interface IAccountService
    {

        Task<AccountBalanceView?> GetAccountBalance(int accountId);
        Task<List<AccountDto>> GetUserAccountsListAsync(UserDto? user);
        Task<AccountDto?> GetUserAccountAsync(int accountId);
        Task<IdentityResult> CreateAccountAsync(CreateAccountDto newAcc);

        Task<IdentityResult> UpdateAccountAsync(AccountDto editAcc);

        Task<IdentityResult> DeleteAccountAsync(int id);
    }
}
