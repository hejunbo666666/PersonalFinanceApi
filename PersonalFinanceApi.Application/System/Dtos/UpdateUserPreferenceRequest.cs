using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 更新用户偏好设置请求
    /// </summary>
    public class UpdateUserPreferenceRequest
    {
        public string Currency { get; set; }
        public string CurrencySymbol { get; set; }
        public bool IsDarkMode { get; set; }
    }
}
