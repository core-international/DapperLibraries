using System;

namespace SpreadsheetLibrary.Internals.Extensions;

/// <summary>
/// CountContainsExtension class.
/// </summary>
internal static class CountContainsExtension
{
    /// <summary>
    /// Counts the contains.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="substring">The substring.</param>
    /// <returns></returns>
    public static int CountContains(this string source, string substring)
    {
        int count = 0, n = 0;

        if (substring != "")
        {
            while ((n = source.IndexOf(substring, n, StringComparison.InvariantCulture)) != -1)
            {
                n += substring.Length;
                ++count;
            }
        }

        return count;
    }
}