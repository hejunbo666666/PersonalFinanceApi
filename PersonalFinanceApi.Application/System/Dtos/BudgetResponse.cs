using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{

    public class BudgetResponse
    {
        public string Id { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryIcon { get; set; }
        public decimal Amount { get; set; }
        public decimal Spent { get; set; }          // 由 Service 实时计算填入
        public decimal Remaining => Amount - Spent;
        public float Percentage => Amount > 0 ? (float)(Spent / Amount * 100) : 0f;
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
