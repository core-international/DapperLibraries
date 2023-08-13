#if NET40_OR_GREATER || NETSTANDARD

using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary;

internal static class ParametersUsingReflection
{
    internal static (string, CommandType?) UseDynamicParameter(this IDapperContext context, string sql, object param, CommandType? commandType = null)
    {
        if (commandType.HasValue)
        {
            if (commandType == CommandType.StoredProcedure && context.Factory.GetType().Name.Contains("SqlClient"))
            {
                commandType = CommandType.Text;
                var parameters = ToDynamicParameters(param) ?? new DynamicParameters();
                sql = $@"EXEC {sql} {string.Join(",", parameters.ParameterNames.Select(p => $"@{p}=@{p}").ToArray())}";
            }
        }
        else
        {
            commandType = CommandType.Text;
        }

        return (sql, commandType);
    }

    internal static DynamicParameters ToDynamicParameters(object param)
    {
        if (param == null)
        {
            return new DynamicParameters();
        }

        if (param is DynamicParameters dp)
        {
            return dp;
        }

        if (param is IEnumerable<KeyValuePair<string, object>> dictionary)
        {
            return new DynamicParameters(dictionary);
        }

        var result = new DynamicParameters();
        foreach (var prop in param.GetType().GetProperties())
        {
            result.Add(prop.Name, prop.GetValue(param, new object[0]));
        }

        return result;
    }
}

#endif