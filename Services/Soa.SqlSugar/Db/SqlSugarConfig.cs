namespace Soa.SqlSugar;

/// <summary>
/// SqlSugar 数据库配置
/// </summary>
public sealed class SqlSugarConfig : ConnectionConfig
{
    /// <summary>
    /// 是否驼峰转下划线
    /// </summary>
    public bool IsUnderLine { get; set; }

    /// <summary>
    /// 当前连接是否启用读写分离
    /// </summary>
    public bool EnableReadWriteSeparate { get; set; }

    /// <summary>
    /// 当前连接的从库配置
    /// </summary>
    public List<SlaveConnectionConfig> SlaveConnections { get; set; } = new();
}