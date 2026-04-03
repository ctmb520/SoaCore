namespace Soa.Core;
public static class StringTool
{
    public static string CreateNo()
    {
        string strRandom = new Random().Next(1000, 100000000).ToString();
        return DateTime.Now.ToString("yyyyMMddHHmmss") + strRandom;
    }
    /// <summary>  
    /// 获取时间戳  13位
    /// </summary>  
    /// <returns></returns>  
    public static string GetTimeStamp(this DateTime date)
    {
        TimeSpan ts = date.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, 0);
        return Convert.ToInt64(ts.TotalSeconds * 1000).ToString() + GetRandom();
    }
    public static string GetRandom(int length = 4)
    {
        var result = new StringBuilder();
        for (var i = 0; i < length; i++)
        {
            var r = new Random(Guid.NewGuid().GetHashCode());
            result.Append(r.Next(0, 10));
        }
        return result.ToString();
    }

    public static string Reverse(this string input)
    {
        return new string(input.ToCharArray().Reverse<char>().ToArray());
    }

    /// <summary>
    /// 首字母小写
    /// </summary>
    public static string FirstCharToLower(this string? input)
    {
        if (string.IsNullOrEmpty(input))
            return input ?? string.Empty;

        if (input.Length == 1)
            return char.ToLowerInvariant(input[0]).ToString();

        return char.ToLowerInvariant(input[0]) + input.Substring(1);
    }

    /// <summary>
    /// 首字母大写
    /// </summary>
    public static string FirstCharToUpper(this string? input)
    {
        if (string.IsNullOrEmpty(input))
            return input ?? string.Empty;

        if (input.Length == 1)
            return char.ToUpperInvariant(input[0]).ToString();

        return char.ToUpperInvariant(input[0]) + input.Substring(1);
    }
}