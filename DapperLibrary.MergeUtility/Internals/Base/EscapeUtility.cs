using System.Text.RegularExpressions;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Base;

internal static class EscapeUtility
{
    public static string Escape(string? parameter)
    {
        return $"{{{parameter}}}";
    }

    public static bool IsExcaped(string? commandText, Match match)
    {
        if (commandText != null && match.Index > 0 && commandText[match.Index - 1] == '{' &&
            commandText.Length >= match.Index + match.Length &&
            commandText[match.Index + match.Length] == '}')
        {
            return true;
        }

        return false;
    }

    public static string? ReplaceParameterInCommandText(string? commandText, string? parameter, 
        string? targetName, bool searchAll)
    {
        var parameterIndex = ParameterIndex.GetFromCommandText(commandText, parameter);
        while (parameterIndex >= 0)
        {
            commandText =
                $"{(commandText??string.Empty).Substring(0, 
                    parameterIndex)}{targetName}{commandText?.Substring(parameterIndex + 
                                                                                parameter?.Length??0)}";
            parameterIndex = ParameterIndex.GetFromCommandText(commandText, parameter);
            if (!searchAll)
            {
                break;
            }
        }

        return commandText;
    }
}