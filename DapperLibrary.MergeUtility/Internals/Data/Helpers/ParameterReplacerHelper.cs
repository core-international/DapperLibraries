#if NET461
extern alias ms;
using DbType = ms::System.Data.DbType;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DbType = System.Data.DbType;
using DbParameter = System.Data.Common.DbParameter;
#endif
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using DapperLibrary.Base;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Helpers;

internal static class ParameterReplacerHelper
{
    public static string GetAsParameterIndex(int index)
    {
        return $"{{{index}}}";
    }

    public static DbParameter GetDatabaseParameter(IDapperContext context, int offset, int i, DbType parameterType,
        object? parameterValue)
    {
        return context.ParameterUtility.GetParameter(
            "Par" + (i + offset).ToString(CultureInfo.InvariantCulture),
            parameterType, parameterValue)!;
    }

    public static string? GetPatchedParameterName(IDapperContext context, DbParameter? databaseParameter)
    {

        if (databaseParameter != null)
        {
            if (!databaseParameter.ParameterName.StartsWith(context.DatabaseModel.ParameterPrefix))
            {
                return context.DatabaseModel.ParameterPrefix +
                       databaseParameter.ParameterName;
            }

            return databaseParameter.ParameterName;
        }

        return null;
    }

    public static string ReplaceAnonymousParameters<T>(IDapperContext context, string? commandText, int offset,
        out T[] databaseParameters, object?[]? parameterValues) where T : DbParameter
    {
        commandText ??= string.Empty;
        var regex = new Regex("\\{[0-9]+\\}");
        var matches = regex.Matches(commandText);
        var indexes = new List<int>();
        for (var i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            if (EscapeUtility.IsExcaped(commandText, match))
            {
                continue;
            }

            indexes.Add(int.Parse(commandText.Substring(match.Index + 1, match.Length - 2)) + offset);
        }

        databaseParameters = new T[indexes.Count];
        for (var i = 0; i < indexes.Count; i++)
        {
            var match = regex.Match(commandText);
            databaseParameters[i] =
                (T)GetDatabaseParameter(context, offset, i, default, parameterValues?[indexes[i]]);
            if (EscapeUtility.IsExcaped(commandText, match))
            {
                continue;
            }

            commandText = commandText.Substring(0, match.Index) +
                          GetPatchedParameterName(context, databaseParameters[i]) +
                          commandText.Substring(match.Index + match.Length);
        }

        return commandText;
    }

    public static string? ReplaceAnonymousParameters(string? sqlPart, ref int offset)
    {
        offset--;
        var indexOf = ParameterHandler.GetParameterIndex(sqlPart, CreateHelper.AnonymousParameter);
        while (indexOf >= 0)
        {
            offset++;
            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                CreateHelper.AnonymousParameter, EscapeUtility.Escape(offset.ToString()), false);
            indexOf = ParameterHandler.GetParameterIndex(sqlPart, CreateHelper.AnonymousParameter);
        }

        offset++;
        return sqlPart;
    }

    public static string? ReplaceNamedParameters(IDapperContext context, string? commandText, int offset,
        out DbParameter[] databaseParameters, object?[] parameterValues)
    {
        commandText ??= string.Empty;
        databaseParameters = new DbParameter[parameterValues.Length - 1 + 1];
        for (var i = 0; i <= parameterValues.Length - 1; i++)
        {
            databaseParameters[i] = GetDatabaseParameter(context, offset, i,
                ParameterTypeHelper.GetParameterType(parameterValues[i]), parameterValues[i]);
            var parameter = EscapeUtility.Escape((i + offset).ToString(CultureInfo.InvariantCulture));
            if (parameter != null && (commandText?.Contains(parameter)??false))
            {
                commandText = EscapeUtility.ReplaceParameterInCommandText(commandText, parameter,
                    GetPatchedParameterName(context, databaseParameters[i]), true);
            }
            else
            {
                var indexOf = ParameterHandler.GetParameterIndex(commandText, CreateHelper.AnonymousParameter);
                if (indexOf >= 0)
                {
                    commandText = commandText?.Substring(0, indexOf) +
                                  GetPatchedParameterName(context, databaseParameters[i]) +
                                  commandText?.Substring(indexOf + 3);
                }
            }
        }

        return commandText;
    }

    public static string? ReplaceToNoOffsetParameters(string? sqlPart, int offset)
    {
        var i = 0;
        var parameter = EscapeUtility.Escape(offset.ToString());
        var indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter);
        while (indexOf >= 0)
        {
            if (EscapeUtility.Escape(offset.ToString()) == EscapeUtility.Escape(i.ToString()))
            {
                break;
            }

            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                EscapeUtility.Escape(offset.ToString()), EscapeUtility.Escape(i.ToString()), false);
            var parameter1 = EscapeUtility.Escape(offset.ToString());
            indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter1);
            if (indexOf < 0)
            {
                offset++;
                i++;
                var parameter2 = EscapeUtility.Escape(offset.ToString());
                indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter2);
            }
        }

        return sqlPart;
    }

    public static string? ReplaceToOffsetParameters(string? sqlPart, int offset)
    {
        var i = 0;
        var parameter = EscapeUtility.Escape(i.ToString());
        var indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter);
        while (indexOf >= 0)
        {
            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                EscapeUtility.Escape(i.ToString()), EscapeUtility.Escape(offset.ToString()), false);
            var parameter1 = EscapeUtility.Escape(i.ToString());
            indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter1);
            if (indexOf < 0)
            {
                offset++;
                i++;
                var parameter2 = EscapeUtility.Escape(i.ToString());
                indexOf = ParameterHandler.GetParameterIndex(sqlPart, parameter2);
            }
        }

        return sqlPart;
    }

    public static string PrepareCommandText1(DapperContext database, string? commandText, int initialOffset, bool useParameters)
    {
        return useParameters
            ? ReplaceAnonymousParameters(commandText, ref initialOffset)??string.Empty
            : commandText??string.Empty;
    }
}