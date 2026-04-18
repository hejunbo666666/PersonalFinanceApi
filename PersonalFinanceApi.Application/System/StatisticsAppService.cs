using PersonalFinanceApi.Application.System.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System
{
    public class StatisticsAppService: IDynamicApiController
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsAppService(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }


        private string UserId => App.User?.FindFirstValue("UserId");

        /// <summary>收支趋势</summary>
        [HttpGet("trend")]
        public async Task<TrendResponse> GetTrend([FromQuery] TrendRequest request)
            => await _statisticsService.GetTrendAsync(UserId, request);

        /// <summary>分类占比</summary>
        [HttpGet("category-stats")]
        public async Task<List<CategoryStatDto>> GetCategoryStats([FromQuery] CategoryStatsRequest request)
            => await _statisticsService.GetCategoryStatsAsync(UserId, request);

    }
}
