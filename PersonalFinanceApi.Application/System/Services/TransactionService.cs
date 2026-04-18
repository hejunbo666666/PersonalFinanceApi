using Dm.util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public class TransactionService : ITransactionService, ITransient
    {
        private readonly Repository<Transaction> _transactionRepo;
        private readonly Repository<Category> _categoryRepo;

        public TransactionService(
            Repository<Transaction> transactionRepo,
            Repository<Category> categoryRepo)
        {
            _transactionRepo = transactionRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<PagedResult<TransactionResponse>> GetTransactionsAsync(
            string userId, GetTransactionsRequest request)
        {
            var query = _transactionRepo.AsQueryable()
                .LeftJoin<Category>((t, c) => t.CategoryId == c.Id)
                .Where((t, c) => t.UserId == userId)
                .WhereIF(!string.IsNullOrEmpty(request.Type), (t, c) => t.Type == request.Type)
                .WhereIF(!string.IsNullOrEmpty(request.CategoryId), (t, c) => t.CategoryId == request.CategoryId)
                .WhereIF(request.StartDate.HasValue, (t, c) => t.TransactionDate >= request.StartDate.Value)
                .WhereIF(request.EndDate.HasValue, (t, c) => t.TransactionDate <= request.EndDate.Value)
                .OrderByDescending((t, c) => t.TransactionDate)
                .Select((t, c) => new TransactionResponse
                {
                    Id = t.Id,
                    CategoryId = t.CategoryId,
                    CategoryName = c.Name,
                    CategoryIcon = c.Icon,
                    Amount = t.Amount,
                    Type = t.Type,
                    TransactionDate = t.TransactionDate,
                    Description = t.Description,
                    Note = t.Note
                });
            var data = await query.ToPageListAsync(request.PageIndex, request.PageSize);


            return new PagedResult<TransactionResponse>
            {
                Items = data,
                TotalCount = await query.CountAsync(),
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
        }

    

        public async Task<bool> AddTransactionAsync(string userId, AddTransactionRequest request)
        {
            var entity = new Transaction
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Type = request.Type,
                TransactionDate = request.TransactionDate,
                Description = request.Description,
                Note = request.Note
            };

            return await _transactionRepo.InsertAsync(entity);
        }

        public async Task<bool> UpdateTransactionAsync(string userId, UpdateTransactionRequest request)
        {
            var entity = await _transactionRepo.AsQueryable()
                .Where(t => t.Id == request.Id && t.UserId == userId)
                .FirstAsync();

            if (entity == null) throw Oops.Oh("交易记录不存在");

            entity.CategoryId = request.CategoryId;
            entity.Amount = request.Amount;
            entity.Type = request.Type;
            entity.TransactionDate = request.TransactionDate;
            entity.Description = request.Description;
            entity.Note = request.Note;

            return await _transactionRepo.UpdateAsync(entity);
        }

        public async Task<bool> DeleteTransactionAsync(string userId, string id)
        {
            var entity = await _transactionRepo.AsQueryable()
                .Where(t => t.Id == id && t.UserId == userId)
                .FirstAsync();

            if (entity == null) throw Oops.Oh("交易记录不存在");

            return await _transactionRepo.DeleteAsync(entity);
        }

        /// <summary>
        /// 获取年度账单
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public async Task<YearlyBillResponse> GetYearlyBillsAsync(string userId, int year)
        {
            var start = new DateTime(year, 1, 1);
            var end = start.AddYears(1);

            // 查询指定年份全部交易
            var transactions = await _transactionRepo.AsQueryable()
                .Where(x => x.UserId == userId)
                .Where(x => x.TransactionDate >= start && x.TransactionDate < end)
                .ToListAsync();

            // 按月份分组
            var monthGroup = transactions
                .GroupBy(x => x.TransactionDate.Month)
                .ToDictionary(g => g.Key, g => g.ToList());

            var monthlyBills = new List<MonthlyBillResponse>();

            decimal totalIncome = 0;
            decimal totalDue = 0;

            // 强制 12 个月
            for (int month = 1; month <= 12; month++)
            {
                decimal income = 0;
                decimal due = 0;

                if (monthGroup.TryGetValue(month, out var monthData))
                {
                    income = monthData
                        .Where(x => x.Type == "INCOME")
                        .Sum(x => x.Amount);

                    due = monthData
                        .Where(x => x.Type == "EXPENSE")
                        .Sum(x => x.Amount);
                }

                totalIncome += income;
                totalDue += due;

                monthlyBills.Add(new MonthlyBillResponse
                {
                    Month = month,
                    Income = income,
                    Due = due
                });
            }

            return new YearlyBillResponse
            {
                TotalIncome = totalIncome,
                TotalDue = totalDue,
                MonthlyBills = monthlyBills
            };

        }
    }
}
