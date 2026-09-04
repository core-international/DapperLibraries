using System.Text.RegularExpressions;
using System.Threading;

namespace DapperLibrary.Base;

internal static class CleanNumberHandler
{
    public static string CleanNumber(string number)
    {
        var decimalSeparator = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        var digitsOnly = new Regex($@"[^[0-9{decimalSeparator}]+");
        return digitsOnly.Replace(number, string.Empty);
    }

    public static object CleanNumber(object parametersValue)
    {
        if (parametersValue is string s)
            return CleanNumber(s);
        return parametersValue;
    }

}