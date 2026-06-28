using Microsoft.AspNetCore.Identity;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Models.View;

namespace Zenith.Services.Interfaces
{
    public interface IBetService
    {
        Task<List<BetView>> GetAccountBetsListAync(int accountId);

        Task<IdentityResult> CreateBet(CreateBetDto createBetDto);

        Task<BetView?> GetBetByIdAsync(int betId);

        Task<IdentityResult> DeleteBetAsync(int betId);

        Task<IdentityResult> UpdateBetAsync(EditBetDto dto);
    }
}
