using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;
using Zenith.Services.Interfaces;
using static Azure.Core.HttpHeader;
using static System.Collections.Specialized.BitVector32;

namespace Zenith.Services.Implementations
{
    public class BetService(ApplicationDbContext context, ITransactionService txnService, IAccountService accountService) : IBetService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ITransactionService _txnService = txnService;
        private readonly IAccountService _accountService = accountService;
        public async Task<List<BetView>> GetAccountBetsListAsync(int accountId)
        {
            var betList = await _context.BetView
                          .Where(b => b.AccountId == accountId)
                          .ToListAsync();

            return betList;

        }

        public async Task<List<Event>> GetEventListAsync(string betType)
        {
            var eventList = await _context.Events
                            .Where(e => e.Type == betType)
                            .ToListAsync() ;
            return eventList;
        }
        public async Task<List<Market>> GetMarketsForEventListAsync(int eventId)
        {
            var marketList = await _context.Markets
                            .Where(m => m.EventId == eventId)
                            .ToListAsync();
            return marketList;
        }
        public async Task<List<Selection>> GetSelectionsForMarketListAsync(int marketId)
        {
            var selectionList = await _context.Selection
                            .Where(s => s.MarketId == marketId)
                            .ToListAsync();
            return selectionList;
        }

        public async Task<IdentityResult> CreateBet(CreateBetDto createBetDto)
        {
            var acc = await _accountService.GetUserAccountAsync(createBetDto.AccountId);

            if (acc == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Account Not Found"
                });
            }

            var balanceAfterBet = acc.Balance - createBetDto.Stake;
            if (balanceAfterBet < 0)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Do no have enough funds to place such a bet"
                });
            }

            // Based on Type of event
            if (createBetDto.BetType == "Lotto")
            {
                Selection selected = new Selection
                {
                    MarketId = createBetDto.MarketId ?? 0,
                    Name = string.Join(",", createBetDto.SelectedNumbers),
                    Odds = 0.0000027m

                };
                try
                {
                    _context.Selection.Add(selected);
                    await _context.SaveChangesAsync();

                    createBetDto.SelectionId = selected.SelectionId; 
                }
                catch(Exception ex)
                {
                    return IdentityResult.Failed(new IdentityError { Description = ex.Message });
                }
                
            }

            var selection = await _context.Selection
                    .Include(s => s.Market)
                    .FirstOrDefaultAsync(s => s.SelectionId == createBetDto.SelectionId);


            if (selection == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Selection not found"
                });
            }
            

            Bet bet = new Bet
            {

                AccountId = createBetDto.AccountId,
                EventId = selection.Market.EventId,
                MarketId = selection.MarketId,
                SelectionId = selection.SelectionId,
                Stake = createBetDto.Stake,
                Odds = selection.Odds,
                Result = (Result)((createBetDto.result != null) ? createBetDto.result : Result.Pending),
                DateCreated = DateTime.UtcNow

            };

            var res = await CreateBetTxn(bet);

            if(!res.Succeeded)
            {
                return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Something Went Wring when creating a bet"
                        });
            } 
            return IdentityResult.Success;

            
        }

        public async Task<IdentityResult> CreateBetTxn(Bet bet)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Bets.Add(bet);
                await _context.SaveChangesAsync();

                // Create Transaction
                var acc = await _accountService.GetUserAccountAsync(bet.AccountId);
                string txnRef = $"U:{acc.UserId}.{acc.AccountNumber}";

                var stakeTxnCreationResult = await _txnService.CreateTransactionAsync(new CreateTxnDto
                {
                    AccountId = bet.AccountId,
                    TxnRef = txnRef,
                    Amount = bet.Stake,
                    Type = TxnType.Stake,
                    TransactionDate = DateTime.UtcNow
                });


                // Check result 
                if (!stakeTxnCreationResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Transaction creation failed"
                        });
                }


                //Commit ONLY if everything succeeded
                await transaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError { Description = "Failed to create bet and transaction " + ex.Message });
            }
        }

        public async Task<IdentityResult> ResolveBetAsync(int betId, Result result)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var bet = await GetFullBetByIdAsync(betId);

                if (bet == null)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Bet not found"
                    });
                }

                if (bet.Result != Result.Pending)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Bet already resolved"
                    });
                }

               
                bet.Result = result;
                bet.DateResolved = DateTime.UtcNow;

                // If WIN then create payout
                switch (result)
                {
                    case Result.Win:

                        bet.PayoutAmount = bet.Stake * bet.Odds;

                        // Create payout transaction
                        break;

                    case Result.Loss:

                        bet.PayoutAmount = 0;
                        break;

                }

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch (Exception)
            {
                await dbTransaction.RollbackAsync();

                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Failed to resolve bet"
                });
            }
        }

        public async Task<BetView?> GetBetByIdAsync(int betId)
        {
            return await _context.BetView
                .FirstOrDefaultAsync(b => b.Id == betId);
        }

        public async Task<Bet?> GetFullBetByIdAsync(int id)
        {
            return await _context.Bets
                .Include(b => b.Event)
                .Include(b => b.Market)
                .Include(b => b.Selection)
                .Include(b => b.Account)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IdentityResult> DeleteBetAsync(int betId)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var bet = await _context.Bets
                    .FirstOrDefaultAsync(x => x.Id == betId);

                if (bet == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Bet not found"
                        });
                }

                _context.Bets.Remove(bet);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = ex.Message
                    });
            }
        }

        public async Task<IdentityResult> UpdateBetAsync(EditBetDto dto)
        {
            try
            {
                var bet = await _context.Bets
                    .FirstOrDefaultAsync(x => x.Id == dto.Id);

                if (bet == null)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Bet not found"
                        });
                }

                bet.Stake = dto.Stake;
                bet.Odds = dto.Odds;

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
