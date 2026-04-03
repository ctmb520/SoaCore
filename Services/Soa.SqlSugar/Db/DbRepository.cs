

namespace Soa.SqlSugar;

/// <summary>
/// 仓储模式对象
/// </summary>
[SuppressSniffer]
public partial class DbRepository<T> : SimpleClient<T> where T : class, new()
{
    protected ITenant itenant = null;//多租户事务、GetConnection、IsAnyConnection等功能

    public DbRepository(ISqlSugarClient context = null) : base(context)//注意这里要有默认值等于null
    {
        //Console.WriteLine("我到这里了");
        Context = DbContext.Db.GetConnectionScopeWithAttr<T>();//ioc注入的对象
        itenant = DbContext.Db;
    }

    #region 仓储方法拓展

    #region 插入

    /// <summary>
    /// 批量插入判断走普通导入还是大数据
    /// </summary>
    /// <param name="data">数据</param>
    /// <param name="threshold">阈值</param>
    /// <returns></returns>
    public virtual async Task<int> InsertOrBulkCopy(List<T> data, int threshold = 10000)
    {
        if (data.Count >= threshold)
            return await Context.Fastest<T>().BulkCopyAsync(data);//大数据导入
        else
            return await Context.Insertable(data).ExecuteCommandAsync();//普通导入
    }

    #endregion 插入

    #region 更新

    #endregion

    #region 列表

    public async Task<List<T>> GetByIdsAsync(dynamic[] lstIds)
    {
        return await Context.Queryable<T>().In(lstIds).ToListAsync();
    }
    
    /// <summary>
    /// 获取列表指定多个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <param name="take">获取所有数量值为0</param>
    /// <returns></returns>
    public virtual Task<List<T>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, T>> selectExpression, int take = 0)
    {
        if (take > 0)
        {
            return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).Take(take).ToListAsync();
        }
        else
        {
            return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).ToListAsync();
        }
        
    }

   
    /// <summary>
    /// 根据条件查询数据
    /// </summary>
    /// <param name="predicate">条件表达式树</param>
    /// <param name="orderByPredicate">排序字段，如e=>e.date</param>
    /// <param name="orderByType">升，降</param>
    /// <param name="take">获取所有数量值为0</param>
    /// <returns></returns>
    public virtual Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, object>> orderByPredicate, OrderByType orderByType, int take=0)
    {
        if(take>0)
        {
            return Context.Queryable<T>().OrderByIF(orderByPredicate != null, orderByPredicate, orderByType)
                            .WhereIF(predicate != null, predicate).Take(take).ToListAsync();
        }
        else
        {
            return Context.Queryable<T>().OrderByIF(orderByPredicate != null, orderByPredicate, orderByType)
                  .WhereIF(predicate != null, predicate).ToListAsync();
        }
    }
    /// <summary>
    /// 根据条件查询数据
    /// </summary>
    /// <param name="predicate">条件表达式树</param>
    /// <param name="strOrderByFileds">排序字段，如name asc,age desc</param>
    /// <param name="take">获取所有数量值为0</param>
    /// <returns></returns>
    public virtual Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, string strOrderByFileds, int take=0)
    {
        if (take> 0)
        {
            return Context.Queryable<T>().OrderByIF(!string.IsNullOrEmpty(strOrderByFileds), strOrderByFileds)
                .Where(predicate).Take(take).ToListAsync();            
        }
        else
        {
            return Context.Queryable<T>().OrderByIF(!string.IsNullOrEmpty(strOrderByFileds), strOrderByFileds)
                .WhereIF(predicate != null, predicate).ToListAsync();
        }
        
    }
    
    /// <summary>
    /// 获取列表指定单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    public virtual Task<List<string>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, string>> selectExpression)
    {
        return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).ToListAsync();
    }

    /// <summary>
    /// 获取列表指定单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    public virtual Task<List<long>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, long>> selectExpression)
    {
        return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).ToListAsync();
    }


    #endregion 列表

    #region 分页列表
    /// <summary>
    /// 根据条件查询分页数据
    /// </summary>
    /// <param name="predicate"></param>
    /// <param name="orderBy"></param>
    /// <param name="pageIndex">当前页面索引</param>
    /// <param name="pageSize">分布大小</param>
    /// <returns></returns>
    public async Task<IPageList<T>> GetPageListAsync(Expression<Func<T, bool>> predicate, string orderBy = "",int pageIndex = 1, int pageSize = 20)
    {
        RefAsync<int> totalCount = 0;
        var page = await Context.Queryable<T>().OrderByIF(!string.IsNullOrEmpty(orderBy), orderBy)
                .WhereIF(predicate != null, predicate).ToPageListAsync(pageIndex, pageSize, totalCount);
        var list = new PageList<T>(page, pageIndex, pageSize, totalCount);
        return list;
    }

    /// <summary>
    /// 根据条件查询分页数据
    /// </summary>
    /// <param name="predicate">判断集合</param>
    /// <param name="orderByType">排序方式</param>
    /// <param name="pageIndex">当前页面索引</param>
    /// <param name="pageSize">分布大小</param>
    /// <param name="orderByExpression"></param>
    /// <returns></returns>
    public async Task<IPageList<T>> GetPageListAsync(Expression<Func<T, bool>> predicate,Expression<Func<T, object>> orderByExpression, OrderByType orderByType, int pageIndex = 1,
        int pageSize = 20)
    {
        RefAsync<int> totalCount = 0;
        var page =await Context.Queryable<T>().WhereIF(predicate != null, predicate).OrderByIF(orderByExpression != null, orderByExpression, orderByType)
                .ToPageListAsync(pageIndex, pageSize, totalCount);
        var list = new PageList<T>(page, pageIndex, pageSize, totalCount);
        return list;
    }

    public async Task<IPageList<T>> GetPageListAsync(string sql, string orderBy = "", int pageIndex = 1, int pageSize = 20)
    {
        RefAsync<int> totalCount = 0;
        var page =await Context.SqlQueryable<T>(sql).OrderByIF(!string.IsNullOrEmpty(orderBy), orderBy).ToPageListAsync(pageIndex, pageSize, totalCount);
        var list = new PageList<T>(page, pageIndex, pageSize, totalCount);
        return list;

    }
    #endregion

    #region 单查

    /// <summary>
    /// 获取指定表的单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    public virtual Task<string> GetFirstAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, string>> selectExpression)
    {
        return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).FirstAsync();
    }

    /// <summary>
    /// 获取指定表的单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    public virtual Task<long> GetFirstAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, long>> selectExpression)
    {
        return Context.Queryable<T>().Where(whereExpression).Select(selectExpression).FirstAsync();
    }

    #endregion 单查

    #region 统计接口
   
    #endregion

    #region 特定接口
    /// <summary>
    /// 执行sql语句并返回List T
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public async Task<List<T>> SqlQueryable(string sql)
    {
        var list = await Context.SqlQueryable<T>(sql).ToListAsync();
        return list;
    }

    public async Task<List<T>> ToChildListAsync(Expression<Func<T, object>> parentIdExpression, object primaryKeyValue)
    {
        return await Context.Queryable<T>().ToChildListAsync(parentIdExpression, primaryKeyValue);
    }
    public async Task<List<T>> ToParentListAsync(Expression<Func<T, object>> parentIdExpression, object primaryKeyValue)
    {
        return await Context.Queryable<T>().ToParentListAsync(parentIdExpression, primaryKeyValue);
    }
    public async Task<List<T>> ToTreeAsync(Expression<Func<T, IEnumerable<object>>> childListExpression, Expression<Func<T, object>> parentIdExpression, object rootValue)
    {
        return await Context.Queryable<T>().ToTreeAsync(childListExpression, parentIdExpression, rootValue);
    }
    #endregion

    #region 获取表的操作接口
    /// <summary>
    ///获取所有的表
    /// </summary>
    /// <returns></returns>
    public List<DbTableInfo> GetDbTables()
    {
        var tables = Context.DbMaintenance.GetTableInfoList(false).OrderBy(p => p.Name).ToList();
        var views = Context.DbMaintenance.GetViewInfoList(false).OrderBy(p => p.Name).ToList();
        if (!views.Any()) return tables;
        var newList = tables.Union(views).ToList();
        return newList;
    }

    /// <summary>
    ///获取表下面所有的字段
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public List<DbColumnInfo> GetDbTablesColumns(string tableName)
    {
        var columns = Context.DbMaintenance.GetColumnInfosByTableName(tableName, false);
        return columns;
    }
    #endregion

    #endregion 仓储方法拓展
}