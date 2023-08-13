using System.Data;
using System.Data.Common;

namespace DapperLibrary.BaseTypes;

public static class ValueExtension
{
    public static T? Value<T>(this DbDataReader row, string columnName)
    {
        return row[columnName].ConvertTo<T>();
    }

    public static T? Value<T>(this DataRow row, string columnName)
    {
        return row[columnName].ConvertTo<T>();
    }
}