using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    public class AddTransactionRequest
    {
        public string CategoryId { get; set; }
        public decimal Amount { get; set; }
        /// <summary>INCOME 或 EXPENSE</summary>
        public string Type { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
    }
}
