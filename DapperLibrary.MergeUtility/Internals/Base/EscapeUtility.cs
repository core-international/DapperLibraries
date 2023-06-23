using System.Text.RegularExpressions;
using DapperLibrary.Internals.Data.Helpers;

namespace DapperLibrary.Internals.Base;

internal static class EscapeUtility
{
    public static string Escape(string parameter)
    {
        return $"{{{parameter}}}";
    }

    public static bool IsExcaped(string commandText, Match match)
    {
        if (match.Index > 0 && commandText[match.Index - 1] == '{' &&
            commandText.Length >= match.Index + match.Length &&
            commandText[match.Index + match.Length] == '}')
        {
            return true;
        }

        return false;
    }

    public static string ReplaceParameterInCommandText(string commandText, string parameter, string targetName,
        bool searchAll)
    {
        var parameterIndex = ParameterHandler.GetParameterIndex(commandText, parameter);
        while (parameterIndex >= 0)
        {
            commandText =
                $"{commandText.Substring(0, parameterIndex)}{targetName}{commandText.Substring(parameterIndex + parameter.Length)}";
            parameterIndex = ParameterHandler.GetParameterIndex(commandText, parameter);
            if (!searchAll)
            {
                break;
            }
        }

        return commandText;
    }
}