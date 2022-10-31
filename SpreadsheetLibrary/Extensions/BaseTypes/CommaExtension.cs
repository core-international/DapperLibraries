using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

/// <summary>
///     CommaExtension class.
/// </summary>
public static class CommaExtension
{
    /// <summary>
    ///     The apice
    /// </summary>
    public const string Apice = "\"";

    /// <summary>
    ///     Cleans the escaped comma.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    public static IList<string> CleanEscapedComma(this IEnumerable<string> values, CultureInfo culture)
    {
        return CleanEscapedComma(values.ToList(), culture);
    }

    /// <summary>
    ///     Cleans the escaped comma.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    public static IList<string> CleanEscapedComma(this List<string> values, CultureInfo culture)
    {
        for (var index = 0; index < values.Count; index++)
        {
            if (index < values.Count - 1)
            {
                if (values[index].StartsWith(Apice))
                {
                    int endIndex;
                    for (endIndex = index; endIndex < values.Count; endIndex++)
                    {
                        if (values[endIndex].EndsWith(Apice))
                        {
                            break;
                        }
                    }

                    if (endIndex >= 0 && endIndex < values.Count)
                    {
                        for (var i = index; i < endIndex; i++)
                        {
                            var newValue = values[index] + culture.TextInfo.ListSeparator + values[index + 1];
                            newValue = RemoveStartEndApice(newValue);
                            values[index] = newValue;
                            values.RemoveAt(index + 1);
                        }
                    }
                    else if (values[index].StartsWith("Apice") && values[index].StartsWith("Apice"))
                    {
                        values[index] = RemoveStartEndApice(values[index]);
                    }
                }
            }
        }

        return values;
    }

    /// <summary>
    ///     Trims the specified trim string.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="trimString">The trim string.</param>
    /// <returns></returns>
    public static string Trim(this string target, string trimString)
    {
        return target.TrimStart(trimString).TrimEnd(trimString);
    }

    /// <summary>
    ///     Trims the end.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="trimString">The trim string.</param>
    /// <returns></returns>
    public static string TrimEnd(this string target, string trimString)
    {
        if (string.IsNullOrEmpty(trimString))
        {
            return target;
        }

        var result = target;
        while (result.EndsWith(trimString))
        {
            result = result.Substring(0, result.Length - trimString.Length);
        }

        return result;
    }

    /// <summary>
    ///     Trims the start.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="trimString">The trim string.</param>
    /// <returns></returns>
    public static string TrimStart(this string target, string trimString)
    {
        if (string.IsNullOrEmpty(trimString))
        {
            return target;
        }

        var result = target;
        while (result.StartsWith(trimString))
        {
            result = result.Substring(trimString.Length);
        }

        return result;
    }

    /// <summary>
    ///     Removes the start end apice.
    /// </summary>
    /// <param name="newValue">The new value.</param>
    /// <returns></returns>
    private static string RemoveStartEndApice(string newValue)
    {
        if (newValue.StartsWith(Apice))
        {
            newValue = newValue.Substring(Apice.Length);
        }

        if (newValue.EndsWith(Apice))
        {
            newValue = newValue.Substring(0, newValue.Length - Apice.Length);
        }

        return newValue;
    }
}