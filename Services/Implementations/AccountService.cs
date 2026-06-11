using Microsoft.EntityFrameworkCore;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Implementations
{
    public class AccountService(IUserService userService, ApplicationDbContext context) : IAccountService
    {
        private readonly IUserService _userService = userService;
        private readonly ApplicationDbContext _context = context;
        public async Task<List<AccountDto>> GetUserAccountsListAsync(UserDto? user)
        {
            var appUser = await _userService.GetUserByEmailAsync(user.Email);
            var accounts = await _context.Accounts
                .Where(a => a.UserId == appUser.UserId)
                .Select(a => new AccountDto
                {
                    UserId = a.UserId,
                    AccountId = a.AccountId,
                    AccountName = a.AccountName,
                    AccountType = a.AccountType,
                    Category = a.Category,
                    Balance = a.Balance,
                    IsClosed = a.IsClosed,
                    DateCreated = a.DateCreated,
                    DateUpdated = a.DateUpdated,
                    DateClosed = a.DateClosed
                })
                .ToListAsync();

            return accounts;
        }
    }
}
