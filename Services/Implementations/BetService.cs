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
            // Checks before bet is even placed
            if (createBetDto.Stake <= 0)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Stake must be greater than zero."
                });
            }
            //Validations
            var eventExists = await _context.Events.AnyAsync(e => e.EventId == createBetDto.EventId);

            if (!eventExists)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Event not found."
                });
            }

            var market = await _context.Markets.FirstOrDefaultAsync(m => m.MarketId == createBetDto.MarketId);

            if (market == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Market not found."
                });
            }

            if (market.EventId != createBetDto.EventId)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Market does not belong to the selected event."
                });
            }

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
                //Lotto Validation 
                if (createBetDto.SelectedNumbers == null)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Please select lotto numbers."
                    });
                }

                else if (createBetDto.SelectedNumbers.Count != 5)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Exactly five numbers must be selected."
                    });
                }

                else if (createBetDto.SelectedNumbers.Distinct().Count() != 5)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Duplicate lotto numbers are not allowed."
                    });
                }

                else if (createBetDto.SelectedNumbers.Any(n => n < 1 || n > 36))
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Numbers must be between 1 and 36."
                    });
                }
                //After validation create selection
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

            var selection = await _context.Selection.Include(s => s.Market).FirstOrDefaultAsync(s => s.SelectionId == createBetDto.SelectionId);

            if (selection == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Selection not found."
                });
            }

            if (selection.MarketId != createBetDto.MarketId)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Selection does not belong to the selected market."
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

                else if (bet.Result != Result.Pending)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Bet already resolved"
                    });
                }

               
                bet.Result = result;
                bet.DateResolved = DateTime.UtcNow;

                var acc = await _accountService.GetUserAccountAsync(bet.AccountId);

                if (acc == null)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Account For Bet Not Found"
                    });
                }

                // If WIN then create payout
                switch (result)
                {
                    case Result.Win:

                        bet.PayoutAmount = bet.Stake * bet.Odds;

                        var payoutResult = await _txnService.CreateTransactionAsync(
                            new CreateTxnDto
                            {
                                AccountId = bet.AccountId,
                                TxnRef = $"U:{acc.UserId}.{acc.AccountNumber}.BET-WIN-{bet.Id}",
                                Amount = bet.PayoutAmount.Value,
                                Type = TxnType.Payout,
                                TransactionDate = DateTime.UtcNow,
                                Description = $"Payout for Bet #{bet.Id}"
                            });

                        if (!payoutResult.Succeeded)
                        {
                            await dbTransaction.RollbackAsync();

                            return IdentityResult.Failed(new IdentityError
                            {
                                Description = "Failed to create payout transaction."
                            });
                        }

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
                else if (bet.Result != Result.Pending)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Resolved bets cannot be deleted."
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
