using System.Data;
using System.Globalization;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;

namespace DapperLibrary;

public static class DataColumnTypeInfererExtension
{
    public static DataTable SetColumnType(
        this DataTable table,
        string columnName,
        CultureInfo? culture = null)
    {
        return DataColumnTypeInferer.SetColumnType(table, columnName, culture);
    }

    public static ColumnTypeInfo InferColumnType(
        this DataTable table,
        string columnName,
        CultureInfo? culture = null)
    {
        return DataColumnTypeInferer.InferColumnType(table, columnName, culture);
    }
}