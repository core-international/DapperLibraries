#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DbParameter = System.Data.Common.DbParameter;
#endif
using System;
using System.Collections.Generic;
using System.Linq;

namespace DapperLibrary.Extensions;

internal static class DbParameterExtension
{
    public static object?[] ToValues<T>(this T[]? parameters) where T : DbParameter
    {
        return parameters?.Select(p => p.Value == DBNull.Value ? null : p.Value).ToArray() ?? new object[0];
    }

    public static KeyValuePair<string, object>[]? CreateColumnValues(this DbParameter[]? parameters)
    {
        return parameters?.Select(p => new KeyValuePair<string, object>(p.SourceColumn, p.Value)).ToArray();
    }
}