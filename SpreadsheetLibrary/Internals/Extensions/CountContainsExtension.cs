using System;

namespace SpreadsheetLibrary.Internals.Extensions;

internal static class CountContainsExtension
{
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