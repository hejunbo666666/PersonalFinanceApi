using PersonalFinanceApi.Core.Model;
using PersonalFinanceApi.Core.Repository;
using SqlSugar;

namespace PersonalFinanceApi.Application.Examples;

/// <summary>
/// 仓储方法使用示例服务
/// 展示如何在 Furion 框架中使用 SqlSugar 的仓储方法
/// 参考文档：https://furion.net/docs/sqlsugar
/// </summary>
public class RepositoryExampleService : ITransient
{
    private readonly Repository<User> _userRepo;

    /// <summary>
    /// 构造函数 - 通过依赖注入获取仓储实例
    /// </summary>
    public RepositoryExampleService(Repository<User> userRepo)
    {
        _userRepo = userRepo;
    }

    #region 查询操作示例

    /// <summary>
    /// 根据ID查询
    /// </summary>
    public User GetUserById(string id)
    {
        return _userRepo.GetById(id);
    }

    /// <summary>
    /// 查询单条记录（结果集不能超过1，不然会提示错误）
    /// </summary>
    public User GetUserSingle(string id)
    {
        return _userRepo.GetSingle(it => it.Id == id);
    }

    /// <summary>
    /// 查询第一条记录
    /// </summary>
    public User GetUserFirst(string id)
    {
        return _userRepo.GetFirst(it => it.Id == id);
    }

    /// <summary>
    /// 查询所有
    /// </summary>
    public List<User> GetAllUsers()
    {
        return _userRepo.GetList();
    }

    /// <summary>
    /// 根据条件查询
    /// </summary>
    public List<User> GetUsersById(string id)
    {
        return _userRepo.GetList(it => it.Id == id);
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    public List<User> GetUsersPaged(string name, int pageIndex, int pageSize)
    {
        var p = new PageModel { PageIndex = pageIndex, PageSize = pageSize };
        var data = _userRepo.GetPageList(it => it.Name == name, p);
        // p.PageCount 包含总页数
        return data;
    }

    /// <summary>
    /// 分页查询（带排序）
    /// </summary>
    public List<User> GetUsersPagedWithOrder(string name, int pageIndex, int pageSize)
    {
        var p = new PageModel { PageIndex = pageIndex, PageSize = pageSize };
        var data = _userRepo.GetPageList(it => it.Name == name, p, it => it.Name, OrderByType.Asc);
        // p.PageCount 包含总页数
        return data;
    }

    /// <summary>
    /// 使用 AsQueryable 进行复杂查询
    /// </summary>
    public List<User> GetUsersByQueryable(string id)
    {
        return _userRepo.AsQueryable().Where(x => x.Id == id).ToList();
    }

    #endregion

    #region 插入操作示例

    /// <summary>
    /// 插入单条数据
    /// </summary>
    public bool InsertUser(User user)
    {
        return _userRepo.Insert(user);
    }

    /// <summary>
    /// 批量插入数据
    /// </summary>
    public bool InsertUsers(List<User> users)
    {
        return _userRepo.InsertRange(users);
    }

    /// <summary>
    /// 插入并返回自增ID
    /// </summary>
    public int InsertUserReturnId(User user)
    {
        return _userRepo.InsertReturnIdentity(user);
    }

    /// <summary>
    /// 使用 AsInsertable 插入
    /// </summary>
    public int InsertUserByAsInsertable(User user)
    {
        return _userRepo.AsInsertable(user).ExecuteCommand();
    }

    #endregion

    #region 删除操作示例

    /// <summary>
    /// 删除实体
    /// </summary>
    public bool DeleteUser(User user)
    {
        return _userRepo.Delete(user);
    }

    /// <summary>
    /// 根据ID删除
    /// </summary>
    public bool DeleteUserById(string id)
    {
        return _userRepo.DeleteById(id);
    }

    /// <summary>
    /// 根据多个ID删除
    /// </summary>
    public bool DeleteUsersByIds(int[] ids)
    {
        // DeleteByIds 返回 bool
        return _userRepo.DeleteByIds(ids.Cast<object>().ToArray());
    }

    /// <summary>
    /// 根据条件删除
    /// </summary>
    public bool DeleteUserByCondition(string id)
    {
        return _userRepo.Delete(it => it.Id == id);
    }

    /// <summary>
    /// 使用 AsDeleteable 删除
    /// </summary>
    public int DeleteUserByAsDeleteable(string id)
    {
        return _userRepo.AsDeleteable().Where(it => it.Id == id).ExecuteCommand();
    }

    #endregion

    #region 更新操作示例

    /// <summary>
    /// 更新实体
    /// </summary>
    public bool UpdateUser(User user)
    {
        return _userRepo.Update(user);
    }

    /// <summary>
    /// 批量更新实体
    /// </summary>
    public bool UpdateUsers(List<User> users)
    {
        return _userRepo.UpdateRange(users);
    }

    /// <summary>
    /// 根据条件更新指定字段
    /// </summary>
    public bool UpdateUserName(string id, string newName)
    {
        return _userRepo.Update(it => new User { Name = newName }, it => it.Id == id);
    }

    /// <summary>
    /// 使用 AsUpdateable 更新（只更新指定列）
    /// </summary>
    public int UpdateUserByAsUpdateable(User user)
    {
        return _userRepo.AsUpdateable(user).UpdateColumns(it => new { it.Name }).ExecuteCommand();
    }

    #endregion

    #region 高级操作示例

    /// <summary>
    /// 获取完整的 db 对象（用于复杂操作）
    /// </summary>
    public List<User> GetUsersByAsSugarClient()
    {
        // 通过 AsSugarClient() 方法可以访问完整的 ISqlSugarClient 功能
        return _userRepo.AsSugarClient().Queryable<User>().ToList();
    }

    /// <summary>
    /// 切换仓储（支持多租户和扩展方法）
    /// </summary>
    public void SwitchRepositoryExample()
    {
        // 切换到其他实体的仓储
        // var orderRepo = _userRepo.ChangeRepository<Repository<Order>>();
        // 注意：需要先定义 Order 实体和 Repository<Order>
    }

    #endregion
}

