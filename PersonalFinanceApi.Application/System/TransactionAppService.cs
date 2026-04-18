using PersonalFinanceApi.Application.System.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System
{
    public class TransactionAppService:IDynamicApiController
    {
        private readonly ITransactionService _transactionService;

        public TransactionAppService(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        private string UserId => App.User?.FindFirstValue("UserId");


        /// <summary>
        /// 获取年度账单
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<YearlyBillResponse> GetYearlyBills(int year)
        {
             return await _transactionService.GetYearlyBillsAsync(UserId, year);
        }

        /// <summary>
        /// 获取交易记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<PagedResult<TransactionResponse>> GetTransactions([FromQuery] GetTransactionsRequest request)
        => await _transactionService.GetTransactionsAsync(UserId, request);

        /// <summary>
        /// 添加交易记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<bool> AddTransaction(AddTransactionRequest request)
            => await _transactionService.AddTransactionAsync(UserId, request);

        /// <summary>
        /// 更新交易记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<bool> UpdateTransaction(UpdateTransactionRequest request)
            => await _transactionService.UpdateTransactionAsync(UserId, request);


        /// <summary>
        /// 删除交易记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<bool> DeleteTransaction(string id)
            => await _transactionService.DeleteTransactionAsync(UserId, id);
    }
}
