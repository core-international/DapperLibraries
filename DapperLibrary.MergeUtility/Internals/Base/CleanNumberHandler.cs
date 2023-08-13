using System.Text.RegularExpressions;
using System.Threading;

namespace DapperLibrary.Base;

internal static class CleanNumberHandler
{
    public static string CleanNumber(string number)
    {
        Regex digitsOnly = new Regex($@"[^[0-9{Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator}]+");
        return digitsOnly.Replace(number, string.Empty);
    }

    public static object CleanNumber(object parametersValue)
    {
        if (parametersValue is string s)
            return CleanNumber(s);
        return parametersValue;
    }

}