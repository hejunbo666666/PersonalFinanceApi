using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>分页查询参数</summary>
    public class GetTransactionsRequest
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        /// <summary>INCOME / EXPENSE / null（全部）</summary>
        public string Type { get; set; }
        public string CategoryId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
