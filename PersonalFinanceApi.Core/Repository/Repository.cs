using Furion;
using SqlSugar;

namespace PersonalFinanceApi.Core.Repository;

/// <summary>
/// 仓储基类 - 继承 SimpleClient，提供仓储方法
/// 参考：https://furion.net/docs/sqlsugar
/// </summary>
/// <typeparam name="T">实体类型</typeparam>
public class Repository<T> : SimpleClient<T> where T : class, new()
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">SqlSugar 客户端，默认值为 null（不能少）</param>
    public Repository(ISqlSugarClient context = null) : base(context)
    {
        // 用手动获取方式支持切换仓储
        base.Context = App.GetService<ISqlSugarClient>();
    }
}

