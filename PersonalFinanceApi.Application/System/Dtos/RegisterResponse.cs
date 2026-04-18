using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Dtos
{
    /// <summary>
    /// 注册响应
    /// </summary>
    public class RegisterResponse
    {
        public string UserId { get; set; }
        public string AccessToken { get; set; }
        public string Message { get; set; }
    }
}
