using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public interface IStatisticsService
    {
        /// <summary>收支趋势</summary>
        Task<TrendResponse> GetTrendAsync(string userId, TrendRequest request);

        /// <summary>分类占比</summary>
        Task<List<CategoryStatDto>> GetCategoryStatsAsync(string userId, CategoryStatsRequest request);
    }
}
