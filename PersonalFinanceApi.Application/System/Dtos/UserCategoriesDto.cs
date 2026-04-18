using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    public class UserCategoriesDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// INCOME（收入）EXPENSE（支出）
        /// </summary>
        public string Type { get; set; }
        public string Icon { get; set; }
    }
}
