using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    public class YearlyBillResponse
    {
        // 总收入
        public decimal TotalIncome { get; set; }
        // 总支出
        public decimal TotalDue { get; set; }

        // 分月明细
        public List<MonthlyBillResponse> MonthlyBills { get; set; }
    }
    public class MonthlyBillResponse
    {
        public int Month { get; set; }
       // 月收入
       public decimal Income { get; set; }
        // 月支出
       public decimal Due { get; set; }

    }
}
