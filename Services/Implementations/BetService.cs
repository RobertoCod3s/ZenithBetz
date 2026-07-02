using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.View;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;
using static Azure.Core.HttpHeader;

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

        public async Task<IdentityResult> CreateSportBet(CreateBetDto createBetDto)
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



            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
               
                Bet bet = new Bet
                {

                    AccountId = createBetDto.AccountId,
                    EventId = selection.Market.EventId,
                    MarketId = selection.MarketId,
                    SelectionId = selection.SelectionId,
                    Stake = createBetDto.Stake,
                    Odds = selection.Odds,
                    Result = Result.Pending,
                    DateCreated = DateTime.Now

                };

                

                _context.Bets.Add(bet);
                await _context.SaveChangesAsync();

                // Create Transaction

                var stakeTxnCreationResult = await _txnService.CreateTransactionAsync(new CreateTxnDto  
                {
                    AccountId = bet.AccountId,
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
                var bet = await _context.Bets.FindAsync(betId);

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
                if (result == Result.Win)
                {
                    var payout = bet.Stake * bet.Odds;

                    bet.PayoutAmount = payout;

                    //Use servive method instead
                    var payoutTxnCreationResult = await _txnService.CreateTransactionAsync(new CreateTxnDto
                    {
                        AccountId = bet.AccountId,
                        Amount = payout,
                        Type = TxnType.Payout,
                        //Direction = TxnDirection.Credit,
                        TransactionDate = DateTime.UtcNow
                    });

                   if(!payoutTxnCreationResult.Succeeded)
                    {
                        await dbTransaction.RollbackAsync();

                        return IdentityResult.Failed(
                            new IdentityError
                            {
                                Description = "Transaction creation failed"
                            });
                    };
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
