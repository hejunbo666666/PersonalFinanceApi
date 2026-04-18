using Furion;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using PersonalFinanceApi.Core;
using SqlSugar;
using System;
using System.IO;

namespace PersonalFinanceApi.Web.Core;

public class Startup : AppStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddConsoleFormatter();
        services.AddJwt<JwtHandler>();

        services.AddCorsAccessor();

        // 注册 SqlSugar ISqlSugarClient（使用 DbContext.Instance）
        // Furion 会自动从 appsettings.json 读取 ConnectionConfigs 配置
        services.AddSingleton<ISqlSugarClient>(provider => DbContext.Instance);



        services.AddControllers()
                .AddInjectWithUnifyResult();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }


        // 1. 获取项目根目录
        var projectRootPath = AppContext.BaseDirectory;
        // 2. 拼接Images文件夹路径
        var imagesFolderPath = Path.Combine(projectRootPath, "Images");

        // 3. 检查并自动创建文件夹（核心：解决文件夹不存在的问题）
        if (!Directory.Exists(imagesFolderPath))
        {
            Directory.CreateDirectory(imagesFolderPath);
        }

        // 启用默认静态文件（wwwroot）
        app.UseStaticFiles();

        // 配置自定义静态文件目录
        app.UseStaticFiles(new StaticFileOptions
        {
            // 使用正确的文件夹路径
            FileProvider = new PhysicalFileProvider(imagesFolderPath),
            // 访问前缀
            RequestPath = "/Images"
        });
        
        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCorsAccessor();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseInject(string.Empty);

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}
