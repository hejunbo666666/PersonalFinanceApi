using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    public class TrendRequest
    {
        /// <summary>WEEK / MONTH / QUARTER / YEAR</summary>
        public string Range { get; set; } = "MONTH";
        /// <summary>INCOME / EXPENSE / null（全部）</summary>
        public string Type { get; set; }
    }
}
