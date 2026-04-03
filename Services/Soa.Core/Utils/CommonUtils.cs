using System.Runtime.InteropServices;

namespace Soa.Core.Utils;

/// <summary>
/// 公共功能
/// </summary>
public static class CommonUtils
{
    
    /// <summary>
    /// 返回物理路径
    /// </summary>
    /// <param name="path1"></param>
    /// <param name="path2"></param>
    /// <returns></returns>
    public static string ToPath(this string path1, string path2)
    {
        //判断是windos还是linux
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return Path.Combine(path1.Replace('\\', '/'), path2.Replace('\\', '/'));
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return Path.Combine(path1.Replace('/', '\\'), path2.Replace('/', '\\'));
        }
        return Path.Combine(path1, path2);
    }
    public static string ToPath(this string path1)
    {
        //判断是windos还是linux
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return path1.Replace('\\', '/');
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return path1.Replace('/', '\\');
        }
        return path1;
    }
}