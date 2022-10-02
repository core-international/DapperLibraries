#if NET40
using System.Collections.Generic;
#endif

namespace SpreadsheetLibrary.Extensions.BaseTypes;

/// <summary>
///     CommaExtension class.
/// </summary>
public static class CommaExtension
{
    public const string Apice = "\"";

    public static void CleanEscapedComma(this List<string> values)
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
                            values[index] = (values[index] + "," + values[index + 1]).Trim(Apice);
                            values.RemoveAt(index + 1);
                        }
                    }
                }
            }
        }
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
}