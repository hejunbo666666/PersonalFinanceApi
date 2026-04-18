using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>收支趋势 - 单个时间点数据</summary>
    public class TrendPointDto
    {
        /// <summary>X轴标签（如 "01-15"、"1月" 等）</summary>
        public string Label { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
    }

}
