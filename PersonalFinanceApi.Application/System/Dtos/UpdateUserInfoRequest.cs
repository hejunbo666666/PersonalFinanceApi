using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 更新用户基本信息请求
    /// </summary>
    public class UpdateUserInfoRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
