using System.Linq;

namespace DapperLibrary.Extensions.BaseTypes;

public static class TrimExtension
{
    /// <summary>
    ///     Trims the end.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string TrimEnd(this string? value, params string[] stringsToTrim)
    {
        if (string.IsNullOrEmpty(value) || stringsToTrim.All(string.IsNullOrEmpty))
        {
            return value ?? string.Empty;
        }

        string stringToTrim = "";
        while (stringsToTrim.Any(s =>
               {
                   var endsWith = value!.EndsWith(s);
                   if (endsWith)
                   {
                       stringToTrim = s;
                   }

                   return endsWith;
               }))
        {
            value = (value ?? string.Empty).Substring(0, (value?.Length ?? 0) - stringToTrim.Length);
        }

        return value ?? string.Empty;
    }

    /// <summary>
    ///     Trims the start.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string TrimStart(this string? value, params string[] stringsToTrim)
    {
        if (string.IsNullOrEmpty(value) || stringsToTrim.All(string.IsNullOrEmpty))
        {
            return value ?? string.Empty;
        }

        string stringToTrim = "";
        while (stringsToTrim.Any(s =>
               {
                   var endsWith = value!.StartsWith(s);
                   if (endsWith)
                   {
                       stringToTrim = s;
                   }

                   return endsWith;
               }))
        {
            value = (value ?? string.Empty).Substring(stringToTrim.Length);
        }

        return (value ?? string.Empty);
    }

    /// <summary>
    /// Trims the specified strings to trim.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string Trim(this string? value, params string[] stringsToTrim)
    {
        return value.TrimStart(stringsToTrim).TrimEnd(stringsToTrim);
    }
}