using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 用户数据统计响应
    /// </summary>
    public class UserDataSummaryDto
    {
        public int TotalTransactions { get; set; }
        public int TotalCategories { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal MonthlyExpense { get; set; }
        public decimal MonthlyBalance { get; set; }
    }
}
