using Microsoft.AspNetCore.Identity;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;

namespace Zenith.Services.Interfaces
{
    public interface IBetService
    {
        Task<List<BetView>> GetAccountBetsListAsync(int accountId);

        Task<List<Event>> GetEventListAsync(string betType);
        Task<List<Market>> GetMarketsForEventListAsync(int eventId);
        Task<List<Selection>> GetSelectionsForMarketListAsync(int marketId);

        Task<BetView?> GetBetByIdAsync(int betId);
        Task<Bet?> GetFullBetByIdAsync(int id);

        Task<IdentityResult> CreateBet(CreateBetDto createBetDto);
        Task<IdentityResult> ResolveBetAsync(int betId, Result result);

        Task<IdentityResult> DeleteBetAsync(int betId);

        Task<IdentityResult> UpdateBetAsync(EditBetDto dto);
    }
}
