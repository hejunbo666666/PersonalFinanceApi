using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>收支趋势响应</summary>
    public class TrendResponse
    {
        public List<TrendPointDto> Points { get; set; }
        /// <summary>时间范围内总收入</summary>
        public decimal TotalIncome { get; set; }
        /// <summary>时间范围内总支出</summary>
        public decimal TotalExpense { get; set; }
        /// <summary>净收入（收入 - 支出）</summary>
        public decimal NetAmount => TotalIncome - TotalExpense;
    }

}
