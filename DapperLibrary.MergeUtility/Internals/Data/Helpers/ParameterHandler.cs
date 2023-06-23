using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Base;

namespace DapperLibrary.Internals.Data.Helpers;

internal static class ParameterHandler
{
    public static int GetParameterIndex(string commandText, string parameter)
    {
        var startIndex = -parameter.Length;
        var indexOf = -1;
        while (true)
        {
            startIndex += parameter.Length;
            if (startIndex >= commandText.Length)
            {
                break;
            }

            indexOf = commandText.IndexOf(parameter, startIndex, StringComparison.Ordinal);
            var indexOfExcapedParameter =
                commandText.IndexOf(EscapeUtility.Escape(parameter), startIndex, StringComparison.Ordinal);
            if (indexOf >= 0)
            {
                if (indexOfExcapedParameter == indexOf - 1 && indexOfExcapedParameter >= 0)
                {
                    continue;
                }
            }

            break;
        }

        return indexOf;
    }

    public static string PrepareCommandText(DapperContext database, string commandText, int initialOffset, bool useParameters)
    {
        return useParameters
            ? ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset)
            : commandText;
    }
}