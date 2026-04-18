using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public interface ITransactionService
    {
         Task<PagedResult<TransactionResponse>> GetTransactionsAsync(string userId, GetTransactionsRequest request);
    Task<bool> AddTransactionAsync(string userId, AddTransactionRequest request);
    Task<bool> UpdateTransactionAsync(string userId, UpdateTransactionRequest request);
    Task<bool> DeleteTransactionAsync(string userId, string id);

        Task<YearlyBillResponse> GetYearlyBillsAsync(string userId, int year);
    }
}
