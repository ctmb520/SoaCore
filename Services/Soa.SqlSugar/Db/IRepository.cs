namespace Soa.SqlSugar;
public interface IRepository<T>: ISimpleClient<T> where T : class, new()
{
    /// <summary>
    /// 根据主值列表查询数据
    /// </summary>
    /// <param name="lstIds">数组</param>
    /// <returns></returns>
    Task<List<T>> GetByIdsAsync(dynamic[] lstIds);
    /// <summary>
    /// 批量插入判断走普通导入还是大数据
    /// </summary>
    /// <param name="data">数据</param>
    /// <param name="threshold">阈值</param>
    /// <returns></returns>
    Task<int> InsertOrBulkCopy(List<T> data, int threshold = 10000);
    
    /// <summary>
    /// 获取列表指定多个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <param name="take">记录数</param>
    /// <returns></returns>
    Task<List<T>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, T>> selectExpression, int take = 0);
    /// <summary>
    /// 根据条件查询数据
    /// </summary>
    /// <param name="predicate">条件表达式树</param>
    /// <param name="strOrderByFileds">排序字段，如name asc,age desc</param>
    /// <param name="take">获取所有数量值为0</param>
    /// <returns></returns>
    Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, string strOrderByFileds, int take = 0);
    /// <summary>
    /// 根据条件查询数据
    /// </summary>
    /// <param name="predicate">条件表达式树</param>
    /// <param name="orderByPredicate">排序字段，如e=>e.date</param>
    /// <param name="orderByType">升，降</param>
    /// <param name="take">获取所有数量值为0</param>
    /// <returns></returns>
    Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, object>> orderByPredicate, OrderByType orderByType, int take = 0);
    /// <summary>
    /// 获取列表指定单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    Task<List<string>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, string>> selectExpression);
    /// <summary>
    /// 获取列表指定单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    Task<List<long>> GetListAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, long>> selectExpression);


    /// <summary>
    /// 获取指定表的单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    Task<string> GetFirstAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, string>> selectExpression);


    /// <summary>
    /// 获取指定表的单个字段
    /// </summary>
    /// <param name="whereExpression">查询条件</param>
    /// <param name="selectExpression">查询字段</param>
    /// <returns></returns>
    Task<long> GetFirstAsync(Expression<Func<T, bool>> whereExpression, Expression<Func<T, long>> selectExpression);
    Task<IPageList<T>> GetPageListAsync(Expression<Func<T, bool>> predicate, string orderBy = "", int pageIndex = 1, int pageSize = 20);
    Task<IPageList<T>> GetPageListAsync(Expression<Func<T, bool>> predicate,Expression<Func<T, object>> orderByExpression, OrderByType orderByType, int pageIndex = 1,int pageSize = 20);
    Task<IPageList<T>> GetPageListAsync(string sql, string orderBy = "", int pageIndex = 1, int pageSize = 20);
    Task<List<T>> SqlQueryable(string sql);

    Task<List<T>> ToChildListAsync(Expression<Func<T, object>> parentIdExpression, object primaryKeyValue);

    Task<List<T>> ToParentListAsync(Expression<Func<T, object>> parentIdExpression, object primaryKeyValue);

    Task<List<T>> ToTreeAsync(Expression<Func<T, IEnumerable<object>>> childListExpression, Expression<Func<T, object>> parentIdExpression, object rootValue);


    /// <summary>
    ///获取所有的表
    /// </summary>
    /// <returns></returns>
    List<DbTableInfo> GetDbTables();

    /// <summary>
    ///     获取表下面所有的字段
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    List<DbColumnInfo> GetDbTablesColumns(string tableName);
}