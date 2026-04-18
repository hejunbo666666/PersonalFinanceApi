namespace PersonalFinanceApi.Application;

/// <summary>
/// 系统服务实现类
/// </summary>
public class SystemService : ISystemService, ITransient
{
    private readonly Repository<User> _userRepo;


    public SystemService(Repository<User> userRepo)
    {
        _userRepo = userRepo;
    }

    /// <summary>
    /// 获取用户列表
    /// </summary>
    /// <returns></returns>
    public User GetDescription()
    {
        // 使用仓储方法 - 根据文档使用 base.GetById() 等仓储 API
        var user = _userRepo.GetById(1);
        return user;
    }

    /// <summary>
    /// 获取用户列表（使用静态 DbContext 方式）
    /// </summary>
    /// <returns></returns>
    public List<User> GetUsersByStatic()
    {
        // 方式2：直接使用静态 DbContext.Instance（不需要依赖注入）
        var result = DbContext.Instance.Queryable<User>().ToList();
        return result;
    }
}
