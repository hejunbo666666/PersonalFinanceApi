using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public class BudgetService : IBudgetService, ITransient
    {
        private readonly Repository<Budget> _budgetRepo;
        private readonly Repository<Transaction> _transactionRepo;
        private readonly Repository<Category> _categoryRepo;

        public BudgetService(
            Repository<Budget> budgetRepo,
            Repository<Transaction> transactionRepo,
            Repository<Category> categoryRepo)
        {
            _budgetRepo = budgetRepo;
            _transactionRepo = transactionRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<List<BudgetResponse>> GetBudgetsAsync(string userId, int year, int month)
        {
            // 1. 查出该用户当月所有预算
            var budgets = await _budgetRepo.AsQueryable()
                .LeftJoin<Category>((b, c) => b.CategoryId == c.Id)
                .Where((b, c) => b.UserId == userId && b.Year == year && b.Month == month)
                .Select((b, c) => new BudgetResponse
                {
                    Id = b.Id,
                    CategoryId = b.CategoryId,
                    CategoryName = c.Name,
                    CategoryIcon = c.Icon,
                    Amount = b.Amount,
                    Month = b.Month,
                    Year = b.Year
                }, true)
                .ToListAsync();

            if (!budgets.Any()) return budgets;

            // 2. 查出该用户当月所有支出交易，按类别分组汇总
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            var spentByCategory = await _transactionRepo.AsQueryable()
                .Where(t => t.UserId == userId
                         && t.Type == "EXPENSE"
                         && t.TransactionDate >= startDate
                         && t.TransactionDate < endDate)
                .GroupBy(t => t.CategoryId)
                .Select(t => new
                {
                    CategoryId = t.CategoryId,
                    TotalSpent = SqlFunc.AggregateSum(t.Amount)
                })
                .ToListAsync();

            // 3. 计算总支出（用于总预算）
            var totalSpent = spentByCategory.Sum(x => x.TotalSpent);

            // 4. 将实际支出填充到预算响应中
            foreach (var budget in budgets)
            {
                if (budget.CategoryId == null)
                {
                    // 总预算：汇总所有支出
                    budget.Spent = totalSpent;
                }
                else
                {
                    // 分类预算：只汇总对应类别的支出
                    budget.Spent = spentByCategory
                        .FirstOrDefault(x => x.CategoryId == budget.CategoryId)?.TotalSpent ?? 0;
                }
            }

            return budgets;
        }

        public async Task<bool> AddBudgetAsync(string userId, AddBudgetRequest request)
        {
            // 同一用户同月同类别不能重复建预算
            var exists = await _budgetRepo.AsQueryable()
                .Where(b => b.UserId == userId
                         && b.Year == request.Year
                         && b.Month == request.Month
                         && b.CategoryId == request.CategoryId)
                .AnyAsync();

            if (exists) throw Oops.Oh("该月份此类别预算已存在");

            var entity = new Budget
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Spent = 0,
                Month = request.Month,
                Year = request.Year
            };

            return await _budgetRepo.InsertAsync(entity);
        }

        public async Task<bool> UpdateBudgetAsync(string userId, UpdateBudgetRequest request)
        {
            var entity = await _budgetRepo.AsQueryable()
                .Where(b => b.Id == request.Id && b.UserId == userId)
                .FirstAsync();

            if (entity == null) throw Oops.Oh("预算不存在");

            entity.Amount = request.Amount;

            return await _budgetRepo.UpdateAsync(entity);
        }

        public async Task<bool> DeleteBudgetAsync(string userId, string id)
        {
            var entity = await _budgetRepo.AsQueryable()
                .Where(b => b.Id == id && b.UserId == userId)
                .FirstAsync();

            if (entity == null) throw Oops.Oh("预算不存在");

            return await _budgetRepo.DeleteAsync(entity);
        }
    }
}
