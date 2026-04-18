using PersonalFinanceApi.Core;
using PersonalFinanceApi.Core.Model;
using SqlSugar;

namespace PersonalFinanceApi.Application.Examples;

/// <summary>
/// SqlSugar 使用示例服务
/// 展示如何在 Furion 框架中使用 SqlSugar 进行数据库操作
/// </summary>
public class SqlSugarExampleService : ITransient
{
    private readonly ISqlSugarClient _db;

    public SqlSugarExampleService(ISqlSugarClient db)
    {
        _db = db;
    }

    #region 查询操作示例

    /// <summary>
    /// 查询所有数据
    /// </summary>
    public List<User> GetAllUsers()
    {
        return _db.Queryable<User>().ToList();
    }

    /// <summary>
    /// 根据ID查询单条数据
    /// </summary>
    public User GetUserById(string id)
    {
        return _db.Queryable<User>()
            .Where(u => u.Id == id)
            .First();
    }

    /// <summary>
    /// 条件查询
    /// </summary>
    public List<User> GetUsersByName(string name)
    {
        return _db.Queryable<User>()
            .Where(u => u.Name.Contains(name))
            .ToList();
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    public (List<User> Data, int Total) GetUsersPaged(int pageIndex, int pageSize)
    {
        var total = 0;
        var data = _db.Queryable<User>()
            .ToPageList(pageIndex, pageSize, ref total);
        return (data, total);
    }

    /// <summary>
    /// 排序查询
    /// </summary>
    public List<User> GetUsersOrdered()
    {
        return _db.Queryable<User>()
            .OrderBy(u => u.Id, OrderByType.Desc)
            .ToList();
    }

    /// <summary>
    /// 查询单条数据（如果不存在返回null）
    /// </summary>
    public User? GetUserByIdOrNull(string id)
    {
        return _db.Queryable<User>()
            .Where(u => u.Id == id)
            .First();
    }

    /// <summary>
    /// 判断数据是否存在
    /// </summary>
    public bool UserExists(string id)
    {
        return _db.Queryable<User>()
            .Where(u => u.Id == id)
            .Any();
    }

    /// <summary>
    /// 统计数量
    /// </summary>
    public int GetUserCount()
    {
        return _db.Queryable<User>().Count();
    }

    #endregion

    #region 插入操作示例

    /// <summary>
    /// 插入单条数据
    /// </summary>
    public int InsertUser(User user)
    {
        return _db.Insertable(user).ExecuteReturnIdentity();
    }

    /// <summary>
    /// 批量插入数据
    /// </summary>
    public int InsertUsers(List<User> users)
    {
        return _db.Insertable(users).ExecuteCommand();
    }

    /// <summary>
    /// 插入数据并返回插入的对象（包含自增ID）
    /// </summary>
    public User InsertUserReturnEntity(User user)
    {
        return _db.Insertable(user).ExecuteReturnEntity();
    }

    #endregion

    #region 更新操作示例

    /// <summary>
    /// 更新单条数据
    /// </summary>
    public bool UpdateUser(User user)
    {
        return _db.Updateable(user).ExecuteCommandHasChange();
    }

    /// <summary>
    /// 批量更新数据
    /// </summary>
    public bool UpdateUsers(List<User> users)
    {
        return _db.Updateable(users).ExecuteCommandHasChange();
    }

    /// <summary>
    /// 根据条件更新指定字段
    /// </summary>
    public bool UpdateUserName(string id, string newName)
    {
        return _db.Updateable<User>()
            .SetColumns(u => u.Name == newName)
            .Where(u => u.Id == id)
            .ExecuteCommandHasChange();
    }

    #endregion

    #region 删除操作示例

    /// <summary>
    /// 根据ID删除数据
    /// </summary>
    public bool DeleteUser(string id)
    {
        return _db.Deleteable<User>()
            .Where(u => u.Id == id)
            .ExecuteCommandHasChange();
    }

    /// <summary>
    /// 根据条件删除数据
    /// </summary>
    public bool DeleteUsersByName(string name)
    {
        return _db.Deleteable<User>()
            .Where(u => u.Name == name)
            .ExecuteCommandHasChange();
    }

    /// <summary>
    /// 根据实体删除数据
    /// </summary>
    public bool DeleteUser(User user)
    {
        return _db.Deleteable(user).ExecuteCommandHasChange();
    }

    #endregion


    #region 原生SQL示例

    /// <summary>
    /// 执行原生SQL查询
    /// </summary>
    public List<User> GetUsersBySql(string name)
    {
        return _db.Ado.SqlQuery<User>("SELECT * FROM User WHERE Name LIKE @name",
            new { name = $"%{name}%" });
    }

    /// <summary>
    /// 执行原生SQL（增删改）
    /// </summary>
    public int ExecuteSql(string sql, object parameters = null)
    {
        return _db.Ado.ExecuteCommand(sql, parameters);
    }

    #endregion

    #region 使用静态 DbContext 方式（不需要依赖注入）

    /// <summary>
    /// 使用静态 DbContext.Instance 方式查询
    /// 这种方式不需要依赖注入，可以直接使用
    /// </summary>
    public List<User> GetUsersByStatic()
    {
        return DbContext.Instance.Queryable<User>().ToList();
    }

    #endregion
}

