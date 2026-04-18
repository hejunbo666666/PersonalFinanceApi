using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    public class UpdateBudgetRequest
    {
        public string Id { get; set; }
        public decimal Amount { get; set; }
    }
}
