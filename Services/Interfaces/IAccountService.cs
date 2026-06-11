using Zenith.Models;
using Zenith.Models.Dto;

namespace Zenith.Services.Interfaces
{
    public interface IAccountService
    {
        Task<List<AccountDto>> GetUserAccountsListAsync(UserDto? user);
    }
}
