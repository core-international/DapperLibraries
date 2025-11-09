using System;
using System.Data;

namespace DapperLibrary;

internal static class RowHasColumnExtension
{
    public static bool SchemaTableRowHasColumn(this DataRow row, string? columnName) => 
        string.Equals(row["ColumnName"].ToString(), columnName, StringComparison.InvariantCultureIgnoreCase);

}