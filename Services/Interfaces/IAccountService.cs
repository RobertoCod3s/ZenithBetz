using Microsoft.AspNetCore.Identity;
using Zenith.Models;
using Zenith.Models.Dto;

namespace Zenith.Services.Interfaces
{
    public interface IAccountService
    {
        Task<List<AccountDto>> GetUserAccountsListAsync(UserDto? user);
        Task<IdentityResult> CreateAccountAsync(CreateAccountDto newAcc);

        Task<IdentityResult> UpdateAccountAsync(AccountDto editAcc);

        Task<IdentityResult> DeleteAccountAsync(int id);
    }
}
