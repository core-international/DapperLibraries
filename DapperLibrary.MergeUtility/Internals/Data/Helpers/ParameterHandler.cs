using System;
using DapperLibrary.Base;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Helpers;

internal static class ParameterHandler
{
    public static int GetParameterIndex(string? commandText, string? parameter)
    {
        if (parameter != null)
        {
            var startIndex = -parameter.Length;
            var indexOf = -1;
            while (true)
            {
                startIndex += parameter.Length;
                if (startIndex >= (commandText?.Length??0))
                {
                    break;
                }

                indexOf = (commandText??string.Empty).IndexOf(parameter, startIndex, StringComparison.Ordinal);
                var indexOfExcapedParameter =
                    (commandText ?? string.Empty).IndexOf(EscapeUtility.Escape(parameter), startIndex, StringComparison.Ordinal);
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

        return -1;
    }

    public static string PrepareCommandText(DapperContext database, string? commandText, int initialOffset, bool useParameters)
    {
        return useParameters
            ? ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset)??string.Empty
            : commandText??string.Empty;
    }
}