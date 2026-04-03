using Furion.DatabaseAccessor;
using System.Collections;

namespace Soa.SqlSugar;

/// <summary>
/// AppStartup启动类
/// </summary>
[AppStartup(98)]
public class Startup : AppStartup
{
    /// <summary>
    /// ConfigureServices中不能解析服务，比如App.GetService()，尤其是不能在ConfigureServices中获取诸如缓存等数据进行初始化，应该在Configure中进行
    /// 服务都还没初始化完成，会导致内存中存在多份 IOC 容器！！
    /// 正确应该在 Configure 中，这个时候服务（IServiceCollection 已经完成 BuildServiceProvider() 操作了
    /// </summary>
    /// <param name="services"></param>
    public void ConfigureServices(IServiceCollection services)
    {
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        //遍历配置
        DbContext.DbConfigs.ForEach(it =>
        {
            var connection = DbContext.Db.GetConnection(it.ConfigId);//获取数据库连接对象
                      
            
            // 检查数据库连接是否有效
            CheckConnectionValid(connection);
            
        });
    }
    /// <summary>
    /// 检查数据库连接字符串是否有效
    /// </summary>
    /// <param name="connection">数据库连接对象</param>
    private void CheckConnectionValid(SqlSugarProvider connection)
    {
        try
        {
            // 尝试打开连接
            connection.Open();
            var result = connection.Ado.GetString("SELECT 1"); // 执行查询
            if (result == "1")
            {
                Console.WriteLine("数据库连接成功");
                connection.DbMaintenance.CreateDatabase();//创建数据库,如果存在则不创建
            }
                
            
        }
        catch
        {
            // 如果连接失败，记录错误并抛出异常
            Console.WriteLine($"无法连接到数据库: {connection.CurrentConnectionConfig.ConfigId}");
            //throw new InvalidOperationException($"无法连接到数据库: {connection.CurrentConnectionConfig.ConfigId}", ex);
        }
        finally
        {
            // 确保连接在检查后被关闭
            connection.Close();
        }
    }    
}