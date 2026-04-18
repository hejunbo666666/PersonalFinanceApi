using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>分类统计响应</summary>
    public class CategoryStatDto
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryIcon { get; set; }
        /// <summary>该分类合计金额</summary>
        public decimal Amount { get; set; }
        /// <summary>该分类交易笔数</summary>
        public int Count { get; set; }
        /// <summary>占比（0~100）</summary>
        public float Percentage { get; set; }
    }
}
