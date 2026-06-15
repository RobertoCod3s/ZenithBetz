using Microsoft.AspNetCore.Identity;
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
                .Where(a => a.UserId == appUser.Id)
                .Select(a => new AccountDto
                {
                    UserId = a.UserId,
                    AccountId = a.AccountId,
                    AccountName = a.AccountName,
                    AccountNumber = a.AccountNumber,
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

        public async Task<string> GenerateAccountNumberAsync()
        {
            string accountNumber;

            do
            {
                accountNumber = "ACC-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

            } while (await _context.Accounts
                .AnyAsync(a => a.AccountNumber == accountNumber));

            return accountNumber;
        }

        public async Task<IdentityResult> CreateAccountAsync(CreateAccountDto newAcc) 
        {
            try
            {
                Account acc = new Account
               {
                   AccountNumber = await GenerateAccountNumberAsync(),
                   AccountName = newAcc.AccountName,
                   AccountType = (Enums.AccountType)newAcc.AccountType,
                   Category = newAcc.Category,
                   Balance = 0m,
                   IsClosed = false,
                   DateCreated = DateTime.UtcNow,
                   UserId = newAcc.UserId,
               };

            
                _context.Accounts.Add(acc);
                await _context.SaveChangesAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(new IdentityError { Description = ex.Message });
            }

        }
    }
}
