using PersonalFinanceApi.Application.System.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System
{
    public class BudgetAppService: IDynamicApiController
    {
        private readonly IBudgetService _budgetService;

        public BudgetAppService(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        private string UserId => App.User?.FindFirstValue("UserId");
       
        /// <summary>
        /// 获取预算列表
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<List<BudgetResponse>> GetBudgets([FromQuery] int year, [FromQuery] int month)
            => await _budgetService.GetBudgetsAsync(UserId, year, month);


        /// <summary>
        /// 添加预算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<bool> AddBudget(AddBudgetRequest request)
            => await _budgetService.AddBudgetAsync(UserId, request);

        /// <summary>
        /// 更新预算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<bool> UpdateBudget([FromBody] UpdateBudgetRequest request)
            => await _budgetService.UpdateBudgetAsync(UserId, request);

        /// <summary>
        /// 删除预算
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<bool> DeleteBudget(string id)
            => await _budgetService.DeleteBudgetAsync(UserId, id);

    }
}
