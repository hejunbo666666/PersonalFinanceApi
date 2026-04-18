using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>分类占比查询请求</summary>
    public class CategoryStatsRequest
    {
        /// <summary>交易类型：INCOME / EXPENSE / null（全部）</summary>
        public string Type { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}
