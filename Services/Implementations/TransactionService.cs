using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Transactions;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;
using Zenith.Services.Interfaces;
using Transaction = Zenith.Models.Transaction;

namespace Zenith.Services.Implementations
{
    public class TransactionService(IUserService userService, IAccountService accountService, ApplicationDbContext context) : ITransactionService
    {
        private readonly IUserService _userService = userService;
        private readonly IAccountService _accService = accountService;
        private readonly ApplicationDbContext _context = context;
        public async Task<List<TxnDto>> GetAccountTransactionsAsync(int accountId)
        {
            var txnListQuery = _context.Transactions
                .Where(txn => txn.AccountId == accountId)
                .Select(txn => new TxnDto
                {
                    Id = txn.Id,
                    AccountId = accountId,
                    TxnRef = txn.TxnRef,
                    TxnDate = txn.TransactionDate,
                    Amount = txn.Amount,
                    Type = txn.Type,
                    Direction = txn.Direction
                });

            var txnList = await txnListQuery.ToListAsync();

            return txnList;
        }

        public async Task<IdentityResult> CreateTransactionAsync(CreateTxnDto createTxnDto)
        { 
            try
            {
                if(createTxnDto.Amount <= 0)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction Amount must be more then 0."
                        });
                }

                else if(createTxnDto.TransactionDate > DateTime.UtcNow){
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction date cannot be in the future"
                        });
                }

                Transaction txn = new Transaction
                {
                    TxnRef = createTxnDto.TxnRef,
                    TransactionDate = createTxnDto.TransactionDate,
                    CaptureDate = DateTime.UtcNow,
                    Amount = createTxnDto?.Amount ?? 0,
                    Type = (TxnType)(createTxnDto?.Type),
                    Direction = createTxnDto.Type switch
                    {
                        TxnType.Deposit or TxnType.Payout => TxnDirection.Credit,
                        TxnType.Withdrawal or TxnType.Stake => TxnDirection.Debit,
                        _ => throw new ArgumentOutOfRangeException(nameof(createTxnDto.Type)) //Should never hit
                    },
                    AccountId = createTxnDto.AccountId,
                };


                //Update Account Balance after transaction
                var acc = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == createTxnDto.AccountId);
                if (acc == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Account not found."
                        });
                } else if (acc.IsClosed)
                {
                    return IdentityResult.Failed(
                       new IdentityError
                       {
                           Description = "Cannot make transactions on closed account"
                       });
                }

                switch (txn.Direction)
                {
                    case TxnDirection.Credit:
                        acc.Balance += txn.Amount;
                        break;
                    
                    case TxnDirection.Debit:
                        decimal balanceAfterTxn = acc.Balance - txn.Amount;
                        if (balanceAfterTxn < 0)
                        {
                            return IdentityResult.Failed(
                            new IdentityError
                            {
                                Description = $"Cannot Remove R{txn.Amount} from Account | R{acc.Balance} Left In Account"
                            });
                        }
                        else
                        {
                            acc.Balance -= txn.Amount;
                        }
                        break;
                }

                acc.DateUpdated = DateTime.UtcNow;

                _context.Add(txn);
                await _context.SaveChangesAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {

                return IdentityResult.Failed(new IdentityError { Description = ex.Message });
            }
        }

        public async Task<TxnDto?> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .Where(txn => txn.Id == id)
                .Select(txn => new TxnDto
                {
                    Id = txn.Id,
                    AccountId = txn.AccountId,
                    TxnRef = txn.TxnRef,
                    TxnDate = txn.TransactionDate,
                    Amount = txn.Amount,
                    Type = txn.Type,
                    Direction = txn.Direction
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IdentityResult> UpdateTransactionAsync(TxnDto dto)
        {
            await using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validate amount
                if (dto.Amount <= 0)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction amount must be greater than zero."
                        });
                }

                // Validate transaction type
                if (!Enum.IsDefined(typeof(TxnType), dto.Type))
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Invalid transaction type."
                        });
                }

                // Fetch transaction
                var txn = await _context.Transactions
                    .FirstOrDefaultAsync(x => x.Id == dto.Id);

                if (txn == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction not found."
                        });
                }

                // Fetch account
                var acc = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.AccountId == txn.AccountId);

                if (acc == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Account not found."
                        });
                }

                // Store original values
                var originalAmount = txn.Amount;
                var originalDirection = txn.Direction;

                // Undo original transaction effect
                if (originalDirection == TxnDirection.Credit)
                {
                    acc.Balance -= originalAmount;
                }
                else
                {
                    acc.Balance += originalAmount;
                }

                // Update transaction fields
                txn.Amount = dto.Amount;
                txn.Type = dto.Type;
                txn.TransactionDate = dto.TxnDate;
                txn.TxnRef = dto.TxnRef;
                txn.Description = dto.Description;

                txn.Direction = dto.Type switch
                {
                    TxnType.Deposit or TxnType.Payout => TxnDirection.Credit,
                    TxnType.Withdrawal or TxnType.Stake => TxnDirection.Debit,
                    _ => throw new ArgumentOutOfRangeException(nameof(dto.Type))
                };

                // Apply new transaction effect
                if (txn.Direction == TxnDirection.Debit)
                {
                    if (acc.Balance < txn.Amount)
                    {
                        return IdentityResult.Failed(
                            new IdentityError
                            {
                                Description = $"Insufficient funds. Available balance: R{acc.Balance:F2}"
                            });
                    }

                    acc.Balance -= txn.Amount;
                }
                else
                {
                    acc.Balance += txn.Amount;
                }

                // Update timestamps
                acc.DateUpdated = DateTime.UtcNow;

                // Uncomment if your Transaction entity has a DateUpdated field
                // txn.DateUpdated = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();

                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = ex.Message
                    });
            }
        }

        public async Task<IdentityResult> DeleteTransactionAsync(int id)
        {
            try
            {
                var txn = await _context.Transactions
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (txn == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction not found."
                        });
                }

                var acc = await _accService.GetUserAccountAsync(txn.AccountId);

                // Store original values
                var originalAmount = txn.Amount;
                var originalDirection = txn.Direction;

                // Undo original transaction effect
                if (originalDirection == TxnDirection.Credit)
                {
                    acc.Balance -= originalAmount;
                }
                else
                {
                    acc.Balance += originalAmount;
                }

                txn.isDeleted = true;

                await _context.SaveChangesAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = ex.Message
                    });
            }
        }


    }
}
