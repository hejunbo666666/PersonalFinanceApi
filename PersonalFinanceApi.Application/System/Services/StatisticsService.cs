using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace PersonalFinanceApi.Application.System.Services
{
    public class StatisticsService : IStatisticsService, ITransient
    {
        private readonly Repository<Transaction> _transactionRepo;
        private readonly Repository<Category> _categoryRepo;

        public StatisticsService(
            Repository<Transaction> transactionRepo,
            Repository<Category> categoryRepo)
        {
            _transactionRepo = transactionRepo;
            _categoryRepo = categoryRepo;
        }




        /// <summary>
        /// 收支趋势
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<TrendResponse> GetTrendAsync(string userId, TrendRequest request)
        {
            var now = DateTime.Now;

            // 根据时间范围决定起始日期和分组粒度
            DateTime startDate;
            string groupMode; // "day" | "week" | "month"

            switch (request.Range?.ToUpper())
            {
                case "WEEK":
                    startDate = now.AddDays(-7);
                    groupMode = "day";
                    break;
                case "QUARTER":
                    startDate = now.AddDays(-90);
                    groupMode = "week";
                    break;
                case "YEAR":
                    startDate = now.AddDays(-365);
                    groupMode = "month";
                    break;
                default: // MONTH
                    startDate = now.AddDays(-30);
                    groupMode = "day";
                    break;
            }

            var transactions = await _transactionRepo.AsQueryable()
                .Where(t => t.UserId == userId && t.TransactionDate >= startDate)
                .WhereIF(!string.IsNullOrEmpty(request.Type), t => t.Type == request.Type)
                .OrderBy(t => t.TransactionDate)
                .ToListAsync();

            // 按粒度分组
            var points = new List<TrendPointDto>();

            if (groupMode == "day")
            {
                var grouped = transactions.GroupBy(t => t.TransactionDate.Date)
                                          .OrderBy(g => g.Key);
                foreach (var g in grouped)
                {
                    points.Add(new TrendPointDto
                    {
                        Label = g.Key.ToString("MM-dd"),
                        Income = g.Where(t => t.Type == "INCOME").Sum(t => t.Amount),
                        Expense = g.Where(t => t.Type == "EXPENSE").Sum(t => t.Amount)
                    });
                }
            }
            else if (groupMode == "week")
            {
                var grouped = transactions
                    .GroupBy(t =>
                    {
                        int week = ISOWeek.GetWeekOfYear(t.TransactionDate);
                        int year = ISOWeek.GetYear(t.TransactionDate);

                        return new { Year = year, Week = week };
                    })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Week);

                foreach (var g in grouped)
                {
                    points.Add(new TrendPointDto
                    {
                        Label = $"{g.Key.Year}W{g.Key.Week}",
                        Income = g.Where(t => t.Type == "INCOME").Sum(t => t.Amount),
                        Expense = g.Where(t => t.Type == "EXPENSE").Sum(t => t.Amount)
                    });
                }
            }
            else // month
            {
                var grouped = transactions
                    .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

                foreach (var g in grouped)
                {
                    points.Add(new TrendPointDto
                    {
                        Label = $"{g.Key.Year}-{g.Key.Month:D2}",
                        Income = g.Where(t => t.Type == "INCOME").Sum(t => t.Amount),
                        Expense = g.Where(t => t.Type == "EXPENSE").Sum(t => t.Amount)
                    });
                }
            }

            return new TrendResponse
            {
                Points = points,
                TotalIncome = transactions.Where(t => t.Type == "INCOME").Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.Type == "EXPENSE").Sum(t => t.Amount)
            };
        }

        /// <summary>
        /// 分类占比
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<CategoryStatDto>> GetCategoryStatsAsync(
       string userId, CategoryStatsRequest request)
        {
            // 默认统计当月
            var startDate = request.StartDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endDate = request.EndDate ?? startDate.AddMonths(1);

            var list = await _transactionRepo.AsQueryable()
                .LeftJoin<Category>((t, c) => t.CategoryId == c.Id)
                .Where((t, c) => t.UserId == userId
                              && t.TransactionDate >= startDate
                              && t.TransactionDate < endDate)
                .WhereIF(!string.IsNullOrEmpty(request.Type), (t, c) => t.Type == request.Type)
                .Select((t, c) => new
                {
                    t.CategoryId,
                    CategoryName = c.Name,
                    CategoryIcon = c.Icon,
                    t.Amount
                })
                .ToListAsync();

            var sql =  _transactionRepo.AsQueryable()
               .LeftJoin<Category>((t, c) => t.CategoryId == c.Id)
               .Where((t, c) => t.UserId == userId
                             && t.TransactionDate >= startDate
                             && t.TransactionDate < endDate)
               .WhereIF(!string.IsNullOrEmpty(request.Type), (t, c) => t.Type == request.Type)
               .Select((t, c) => new
               {
                   t.CategoryId,
                   CategoryName = c.Name,
                   CategoryIcon = c.Icon,
                   t.Amount
               }).ToSqlString();

            var total = list.Sum(x => x.Amount);

            return list
                .GroupBy(x => new { x.CategoryId, x.CategoryName, x.CategoryIcon })
                .Select(g => new CategoryStatDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    CategoryIcon = g.Key.CategoryIcon,
                    Amount = g.Sum(x => x.Amount),
                    Count = g.Count(),
                    Percentage = total > 0 ? (float)(g.Sum(x => x.Amount) / total * 100) : 0f
                })
                .OrderByDescending(s => s.Amount)
                .ToList();
        }
    }
}
