using Microsoft.AspNetCore.Identity;
using Zenith.Models.Dto;

namespace Zenith.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<List<TxnDto>> GetAccountTransactionsAsync(int accountId);

        Task<IdentityResult> CreateTransactionAsync(CreateTxnDto createTxnDto);
    }
}
