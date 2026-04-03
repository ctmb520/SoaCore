namespace Soa.Core;

/// <summary>
/// 当前登录用户信息
/// </summary>
public class UserManager
{
    /// <summary>
    /// 当前用户Id
    /// </summary>
    public static string UserId => (App.User?.FindFirst(ClaimConst.UserId)?.Value);
    
    /// <summary>
    /// 当前用户账号
    /// </summary>
    public static string UserAccount => App.User?.FindFirst(ClaimConst.Account)?.Value;

    /// <summary>
    /// 当前用户昵称
    /// </summary>
    public static string Name => App.User?.FindFirst(ClaimConst.Name)?.Value;  
    /// <summary>
    /// 所属部门
    /// </summary>
    public static string DeptId => App.User?.FindFirst(ClaimConst.DeptId)?.Value;

    /// <summary>
    /// 所属公司
    /// </summary>
    public static string? CompanyId = App.User?.FindFirst(ClaimConst.CompanyId)?.Value;

}