using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 用户信息响应
    /// </summary>
    public class UserInfoDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        /// <summary>
        /// 默认货币类型
        /// </summary>
        public string Currency { get; set; }
        /// <summary>
        /// 货币符号
        /// </summary>
        public string CurrencySymbol { get; set; }
        /// <summary>
        /// 是否开启暗黑模式（0-否，1-是）
        /// </summary>
        public bool IsDarkMode { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
