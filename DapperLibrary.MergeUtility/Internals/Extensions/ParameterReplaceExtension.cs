#if NET461
extern alias ms;
using DbType = ms::System.Data.DbType;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DbType = System.Data.DbType;
using DbParameter = System.Data.Common.DbParameter;
#endif

using DapperLibrary.Base;
using DapperLibrary.Data.Helpers;
using DapperLibrary.DbContexts;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DapperLibrary.Extensions;

internal static class ParameterReplaceExtension
{
    extension(IDapperContext context)
    {
        public string? ReplaceNamedParameters(string? commandText, int offset,
            out DbParameter[] databaseParameters, object?[] parameterValues)
        {
            commandText ??= string.Empty;
            databaseParameters = new DbParameter[parameterValues.Length - 1 + 1];
            for (var i = 0; i <= parameterValues.Length - 1; i++)
            {
                var parameterValue = ParameterTypeHelper.GetParameterType(parameterValues[i]);
                databaseParameters[i] = GetDatabaseParameter(context, offset, i,
                    parameterValue, parameterValues[i]);
                var parameter = EscapeUtility.Escape((i + offset).ToString(CultureInfo.InvariantCulture));
                if (parameter != null && (commandText?.Contains(parameter) ?? false))
                {
                    commandText = EscapeUtility.ReplaceParameterInCommandText(commandText, parameter,
                        GetPatchedParameterName(context, databaseParameters[i]), true);
                }
                else
                {
                    var indexOf = ParameterIndex.GetFromCommandText(commandText,
                        CreateStatement.AnonymousParameter);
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

        public DbParameter GetDatabaseParameter(int offset, int i,
            DbType parameterType, object? parameterValue)
        {
            return ((DapperContext)context).ParameterUtility.GetParameter(
                "Par" + (i + offset).ToString(CultureInfo.InvariantCulture),
                parameterType, parameterValue)!;
        }

        public string? GetPatchedParameterName(DbParameter? databaseParameter)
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

        public string ReplaceAnonymousParameters<T>(string? commandText,
            int offset, out T[] databaseParameters, object?[]? parameterValues) where T : DbParameter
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

                indexes.Add(int.Parse(commandText.Substring(match.Index + 1,
                    match.Length - 2)) + offset);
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
    }
}