using Microsoft.AspNetCore.Identity;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;

namespace Zenith.Services.Interfaces
{
    public interface IBetService
    {
        Task<List<BetView>> GetAccountBetsListAsync(int accountId);

        Task<IdentityResult> CreateSportBet(CreateBetDto createBetDto);
        //Task<IdentityResult> CreateBet(CreateLottoBetDto createBetDto);

        Task<List<Event>> GetEventListAsync(string betType);
        Task<List<Market>> GetMarketsForEventListAsync(int eventId);
        Task<List<Selection>> GetSelectionsForMarketListAsync(int marketId);

        Task<BetView?> GetBetByIdAsync(int betId);

        Task<IdentityResult> DeleteBetAsync(int betId);

        Task<IdentityResult> UpdateBetAsync(EditBetDto dto);
    }
}
