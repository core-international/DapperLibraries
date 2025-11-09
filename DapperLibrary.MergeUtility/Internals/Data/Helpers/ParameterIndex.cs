using System;
using DapperLibrary.Base;

namespace DapperLibrary.Data.Helpers;

internal static class ParameterIndex
{
    public static int GetFromCommandText(string? commandText, string? parameter)
    {
        if (commandText == null || parameter == null)
            return -1;

        var searchStart = 0;

        while (true)
        {
            // Find next raw occurrence
            var index = commandText.IndexOf(parameter, searchStart, StringComparison.Ordinal);

            if (index < 0)
                return -1; // no (more) occurrences

            // Check if this is escaped:  {...}
            var escaped = EscapeUtility.Escape(parameter);
            var escapedIndex = commandText.IndexOf(escaped, searchStart, StringComparison.Ordinal);

            // If escapedIndex == index - 1 ? this @Id is escaped ? skip it
            if (escapedIndex == index - 1)
            {
                // Move start past this escaped block
                searchStart = escapedIndex + escaped.Length;
                continue;
            }

            // Found non-escaped parameter
            return index;
        }
    }
}
