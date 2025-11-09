using System.Data.Common;
using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class ValueExtension
{
    public static T? Value<T>(this DbDataReader row, string columnName)
    {
        return ValueExtensionInternal.Value<T>(row, columnName);
    }

    public static T? Value<T>(this DataRow row, string columnName)
    {
        return ValueExtensionInternal.Value<T>(row, columnName);
    }
}