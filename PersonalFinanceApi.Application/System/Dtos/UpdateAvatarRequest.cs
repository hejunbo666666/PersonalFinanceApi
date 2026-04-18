using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 更新用户头像请求
    /// </summary>
    public class UpdateAvatarRequest
    {
        public string AvatarUrl { get; set; }
        public string AvatarType { get; set; } = "url";
    }
}
