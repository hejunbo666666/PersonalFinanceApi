using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public interface IBudgetService
    {
        Task<List<BudgetResponse>> GetBudgetsAsync(string userId, int year, int month);
        Task<bool> AddBudgetAsync(string userId, AddBudgetRequest request);
        Task<bool> UpdateBudgetAsync(string userId, UpdateBudgetRequest request);
        Task<bool> DeleteBudgetAsync(string userId, string id);
    }
}
