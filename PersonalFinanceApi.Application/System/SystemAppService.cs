namespace PersonalFinanceApi.Application;

/// <summary>
/// 系统服务接口
/// </summary>
public class SystemAppService : IDynamicApiController
{
    private readonly ISystemService _systemService;
    public SystemAppService(ISystemService systemService)
    {
        _systemService = systemService;
    }

    /// <summary>
    /// 获取系统描述
    /// </summary>
    /// <returns></returns>
    [Authorize]
    public User GetDescription()
    {
        return _systemService.GetDescription();
    }


    public string Login()
    {
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>()
            {
                { "UserId", 1 },  // 存储Id
                { "Account",15676282021 }, // 存储用户名
            });
        return accessToken;

    }
}
