namespace Soa.SqlSugar;

/// <summary>
/// 数据库上下文对象
/// </summary>
public static class DbContextLock
{
    private static readonly object SyncRoot = new();
    private static bool _initialized;

    /// <summary>
    /// 读取配置文件中的 SqlSugarSettings:ConnectionStrings 节点
    /// </summary>
    public static List<SqlSugarConfig> DbConfigs { get; private set; }
        
    public static SqlSugarScope Db { get; private set; }

    public static void Init()
    {
        if(_initialized) return;

        lock (SyncRoot)
        {
            if (_initialized) return;

            ConfigureSnowflake();

            DbConfigs = LoadDbConfigs();
            //SqlSugar 数据库实例
            Db = new SqlSugarScope(BuildConnectionConfigs(), db =>
            {
                foreach (var config in DbConfigs)
                {
                    var dbScope = db.GetConnectionScope(config.ConfigId?.ToString());
                    MoreSetting(dbScope);//更多设置
                    ExternalServicesSetting(dbScope, config);//实体拓展配置
                    AopSetting(dbScope); //aop配置
                    FilterSetting(dbScope);//过滤器配置
                }
            });
            _initialized = true;
        }
    }

    private static void ConfigureSnowflake()
    {
        SnowFlakeSingle.WorkId = Convert.ToInt32(App.Configuration["SqlSugarSnowflake:WorkId"]);
        SnowFlakeSingle.DatacenterId = Convert.ToInt32(App.Configuration["SqlSugarSnowflake:DatacenterId"]);
    }
    

    /// <summary>
    /// 获取默认数据库
    /// </summary>
    public static SqlSugarScopeProvider GetDb()
    {
        EnsureInitialized();
        return Db.GetConnectionScope(SqlsugarConst.DB_Default);
    }

    /// <summary>
    /// 获取指定库
    /// </summary>
    /// <param name="configId">库标识</param>
    public static SqlSugarScopeProvider GetDb(string configId)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(configId))
            configId = SqlsugarConst.DB_Default;

        return Db.GetConnectionScope(configId);
    }

    /// <summary>
    /// 获取租户对象
    /// </summary>
    public static ITenant GetTenant()
    {
        EnsureInitialized();
        return Db.AsTenant();
    }
    private static void EnsureInitialized()
    {
        if (!_initialized || Db == null)
            throw new InvalidOperationException("DbContext 尚未初始化，请先调用 DbContext.Init()。");
    }
    /// <summary>
    /// 加载数据库配置
    /// </summary>
    private static List<SqlSugarConfig> LoadDbConfigs()
    {
        var configs = App.GetConfig<List<SqlSugarConfig>>(SqlsugarConst.ConfigPath);

        if (configs == null || configs.Count == 0)
            throw new Exception($"未找到数据库配置节点：{SqlsugarConst.ConfigPath}");

        if (configs.Any(x => string.IsNullOrWhiteSpace(x.ConfigId?.ToString())))
            throw new Exception("数据库配置中的 ConfigId 不能为空。");

        var duplicateConfigIds = configs
            .GroupBy(x => x.ConfigId?.ToString(), StringComparer.OrdinalIgnoreCase)
            .Where(x => x.Count() > 1)
            .Select(x => x.Key)
            .ToList();

        if (duplicateConfigIds.Count > 0)
            throw new Exception($"数据库 ConfigId 存在重复：{string.Join(",", duplicateConfigIds)}");

        foreach (var config in configs)
        {
            if (string.IsNullOrWhiteSpace(config.ConnectionString))
                throw new Exception($"数据库[{config.ConfigId}] 的 ConnectionString 不能为空。");

            if (config.EnableReadWriteSeparate)
            {
                if (config.SlaveConnections == null || config.SlaveConnections.Count == 0)
                    throw new Exception($"数据库[{config.ConfigId}] 开启了读写分离，但未配置 SlaveConnections。");

                if (config.SlaveConnections.Any(x => string.IsNullOrWhiteSpace(x.ConnectionString)))
                    throw new Exception($"数据库[{config.ConfigId}] 的从库连接字符串不能为空。");
            }
        }

        return configs;
    }

    /// <summary>
    /// 构建 SqlSugar 连接配置
    /// </summary>
    private static List<ConnectionConfig> BuildConnectionConfigs()
    {
        var result = new List<ConnectionConfig>();

        foreach (var item in DbConfigs)
        {
            // 复制出新的配置，避免直接污染原始配置对象
            var config = new SqlSugarConfig
            {
                ConfigId = item.ConfigId,
                ConnectionString = item.ConnectionString,
                DbType = item.DbType,
                DbLinkName = item.DbLinkName,
                IsAutoCloseConnection = item.IsAutoCloseConnection,
                InitKeyType = item.InitKeyType,
                IndexSuffix = item.IndexSuffix,
                LanguageType = item.LanguageType,
                MoreSettings = item.MoreSettings,
                SqlMiddle = item.SqlMiddle,
                IsUnderLine = item.IsUnderLine,
                EnableReadWriteSeparate = item.EnableReadWriteSeparate,
                SlaveConnections = item.SlaveConnections ?? new List<SlaveConnectionConfig>()
            };

            // 只有当前连接显式配置了读写分离，才启用
            if (config.EnableReadWriteSeparate && config.SlaveConnections.Count > 0)
            {
                config.SlaveConnectionConfigs = config.SlaveConnections;
            }
            else
            {
                config.SlaveConnectionConfigs = null;
            }

            result.Add(config);
        }

        return result.Cast<ConnectionConfig>().ToList();
    }

    /// <summary>
    /// 实体扩展配置
    /// </summary>
    private static void ExternalServicesSetting(SqlSugarScopeProvider db, SqlSugarConfig config)
    {
        db.CurrentConnectionConfig.ConfigureExternalServices = new ConfigureExternalServices
        {
            EntityNameService = (type, entity) =>
            {
                if (config.IsUnderLine && !entity.DbTableName.Contains('_'))
                {
                    entity.DbTableName = UtilMethods.ToUnderLine(entity.DbTableName);
                }
            },
            EntityService = (property, column) =>
            {
                // 默认非主键字段允许为空
                if (!column.IsPrimarykey)
                {
                    column.IsNullable = true;
                }

                // 驼峰转下划线
                if (config.IsUnderLine && !column.IsIgnore && !column.DbColumnName.Contains('_'))
                {
                    column.DbColumnName = UtilMethods.ToUnderLine(column.DbColumnName);
                }
            }
        };
    }

    /// <summary>
    /// AOP 设置
    /// </summary>
    public static void AopSetting(SqlSugarScopeProvider db)
    {
        var config = db.CurrentConnectionConfig;

        // 设置超时时间
        db.Ado.CommandTimeOut = 60;
        // 打印SQL语句 SQL 执行前日志
        db.Aop.OnLogExecuting = (sql, pars) =>
        {
            //如果是开发环境就打印sql
            if (App.HostEnvironment.IsDevelopment())
            {
                if (sql.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    WriteSqlLog($"查询 {config.ConfigId} 库");
                }
                else if (sql.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase) ||
                         sql.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    WriteSqlLog($"写入 {config.ConfigId} 库");
                }
                else if (sql.StartsWith("DELETE", StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    WriteSqlLog($"删除 {config.ConfigId} 库");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    WriteSqlLog($"执行 {config.ConfigId} 库 SQL");
                }

                Console.WriteLine(UtilMethods.GetSqlString(config.DbType, sql, pars));
                WriteSqlLog($"{config.ConfigId} 库 SQL 结束");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        };
        //SQL 执行异常日志
        db.Aop.OnError = ex =>
        {
            if (App.HostEnvironment.IsDevelopment())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                WriteSqlLog($"{config.ConfigId} 库 SQL 异常");

                if (ex.Parametres is SugarParameter[] parameters)
                {
                    Console.WriteLine(UtilMethods.GetSqlString(config.DbType, ex.Sql, parameters));
                }
                else
                {
                    Console.WriteLine(ex.Sql);
                }

                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        };
        //插入/更新实体前自动赋值
        db.Aop.DataExecuting = (oldValue, entityInfo) =>
        {
            if (entityInfo.OperationType == DataFilterType.InsertByObject)
            {
                // long 主键自动赋雪花ID
                if (entityInfo.EntityColumnInfo.IsPrimarykey &&
                    entityInfo.EntityColumnInfo.PropertyInfo.PropertyType == typeof(long))
                {
                    var value = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                    if (value == null || (long)value == 0)
                    {
                        entityInfo.SetValue(SnowFlakeSingle.instance.NextId());
                    }
                }

                // string 主键自动赋 GUID
                if (entityInfo.EntityColumnInfo.IsPrimarykey &&
                    entityInfo.EntityColumnInfo.PropertyInfo.PropertyType == typeof(string))
                {
                    var value = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                    if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    {
                        entityInfo.SetValue(Guid.NewGuid().ToString("N"));
                    }
                }

                if (entityInfo.PropertyName == nameof(BaseEntity.F_CreateTime))
                {
                    entityInfo.SetValue(DateTime.Now);
                }

                if (App.User != null)
                {
                    if (entityInfo.PropertyName == nameof(BaseEntity.F_CreateName))
                    {
                        entityInfo.SetValue(App.User.FindFirst(ClaimConst.Name)?.Value);
                    }
                }
            }

            if (entityInfo.OperationType == DataFilterType.UpdateByObject)
            {
                if (entityInfo.PropertyName == nameof(BaseEntity.F_UpdateTime))
                {
                    entityInfo.SetValue(DateTime.Now);
                }

                if (App.User != null)
                {
                    if (entityInfo.PropertyName == nameof(BaseEntity.F_UpdateName))
                    {
                        entityInfo.SetValue(App.User.FindFirst(ClaimConst.Name)?.Value);
                    }
                }
            }
        };

        db.Aop.DataExecuted = (value, entity) =>
        {
        };
    }

    /// <summary>
    /// 更多配置
    /// </summary>
    private static void MoreSetting(SqlSugarScopeProvider db)
    {
        db.CurrentConnectionConfig.MoreSettings = new ConnMoreSettings
        {
            SqlServerCodeFirstNvarchar = true//设置默认nvarchar
        };
    }

    /// <summary>
    /// 过滤器设置
    /// </summary>
    public static void FilterSetting(SqlSugarScopeProvider db)
    {
        // LogicDeletedEntityFilter(db);
    }

    /// <summary>
    /// 假删除过滤器
    /// </summary>
    private static void LogicDeletedEntityFilter(SqlSugarScopeProvider db)
    {
    }

    /// <summary>
    /// 输出 SQL 日志
    /// </summary>
    private static void WriteSqlLog(string msg)
    {
        Console.WriteLine($"============== {msg} ==============");
    }
}