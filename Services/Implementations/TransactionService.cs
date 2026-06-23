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
                    BetId = createTxnDto?.BetId
                };

                _context.Add(txn);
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
