using Furion;
using Microsoft.Extensions.DependencyInjection;
using PersonalFinanceApi.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Core
{
    public class Startup : AppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // 注册仓储 Repository<T> - 这是 SqlSugar 的仓储基类
            // 使用泛型方式注册，支持所有实体类型的仓储
            services.AddScoped(typeof(Repository<>), typeof(Repository<>));
        }
    }
}
