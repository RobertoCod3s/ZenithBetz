using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Implementations
{
    public class AccountService(IUserService userService, ApplicationDbContext context) : IAccountService
    {
        private readonly IUserService _userService = userService;
        private readonly ApplicationDbContext _context = context;

        public IQueryable<AccountDto> GetAllAccountsInfo(string? search)
        {
            var query = _context.Accounts
                .Select(a => new AccountDto
                {
                    UserId = a.UserId,
                    AccountId = a.AccountId,
                    AccountNumber = a.AccountNumber,
                    AccountName = a.AccountName,
                    AccountType = a.AccountType,
                    Category = a.Category,
                    Balance = a.Balance,
                    IsClosed = a.IsClosed,
                    DateCreated = a.DateCreated,
                    DateUpdated = a.DateUpdated,
                    DateClosed = a.DateClosed,
                    UserEmail = a.User.Email
                });

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(a =>
                    a.AccountNumber.Contains(search) ||
                    a.AccountName.Contains(search) ||
                    a.Category.Contains(search) ||
                    a.UserEmail!.Contains(search));
            }

            return query;
        }
        public async Task<AccountBalanceView?> GetAccountBalance(int accountId)
        {
            return await _context.AccountBalances
                .Where(x => x.AccountId == accountId)
                .FirstOrDefaultAsync();
        }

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

        public async Task<AccountDto?> GetUserAccountAsync(int accountId)
        {
            var accountQuery = _context.Accounts
                .Where(a => a.AccountId == accountId)
                .Select(acc => new AccountDto
                {
                    UserId = acc.UserId,
                    AccountId = acc.AccountId,
                    AccountNumber = acc.AccountNumber,
                    AccountName = acc.AccountName,
                    AccountType = acc.AccountType,
                    Category = acc.Category,
                    Balance = acc.Balance,
                    IsClosed = acc.IsClosed,
                    DateCreated = acc.DateCreated,
                    DateUpdated = acc.DateUpdated,
                    DateClosed = acc.DateClosed,
                    UserEmail = acc.User.Email 
                });
            var account = await accountQuery.FirstOrDefaultAsync();
                
            return account;
        }

        private async Task<string> GenerateAccountNumberAsync()
        {
            string accountNumber;

            do
            {
                accountNumber = $"ACC-{Guid.NewGuid():N}".Substring(0, 14).ToUpper();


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
                   // User = await _userService.GetUserByIdAsync(newAcc.UserId),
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

        public async Task<IdentityResult> UpdateAccountAsync(AccountDto editAcc)
        {
            try
            {
                var acc = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.AccountId == editAcc.AccountId);

                if (acc == null)
                {
                    return IdentityResult.Failed(
                            new IdentityError { Description = "Account Not Found" }
                        );
                }

                if (editAcc.IsClosed && acc.Balance != 0)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Account balance must be zero before closing."
                        });
                }

                acc.AccountName = editAcc.AccountName;
                acc.AccountType = editAcc.AccountType;
                acc.Category = editAcc.Category;
                //acc.Balance = editAcc.Balance;
                acc.IsClosed = editAcc.IsClosed;
                if (acc.IsClosed == true)
                {
                    acc.DateClosed = DateTime.UtcNow;
                }
                acc.DateUpdated = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(new IdentityError { Description = ex.Message });
            }
        }

        public async Task<IdentityResult> DeleteAccountAsync(int id)
        {
            try
            {
                var acc = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.AccountId == id);

                if (acc == null)
                {
                    return IdentityResult.Failed(
                            new IdentityError { Description = "Account Not Found" }
                        );
                } else if(acc.IsClosed == false)
                {
                    return IdentityResult.Failed(
                            new IdentityError { Description = "Account Still Active, Failed To Delete" }
                        );
                }
                else if (!(acc.Balance == 0m))
                {
                    return IdentityResult.Failed(
                            new IdentityError { Description = "Account Still Has Money, Failed To Delete" }
                        );
                }
                acc.DateUpdated = DateTime.UtcNow;
                _context.Accounts.Remove(acc);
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
