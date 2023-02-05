using System;
using System.Data;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;

namespace DapperLibrary.Extensions.Data.Context;

public static class SchemaHelper
{
    public static DataTable GetSchemaTable(this DapperContext dapperContext, string tableName, out string cacheKey)
    {
        cacheKey = $"select * from {dapperContext.EncloseInIdentifiers(tableName)} where 0=1";
        var commandText = cacheKey;
        var dataTable = CacheUtility.Instance.GetValueFromCache(cacheKey, () =>
        {
            using var dataReader = dapperContext.GetDataReader(CommandBehavior.KeyInfo | CommandBehavior.SchemaOnly, commandText);
            return dataReader.GetSchemaTable();
        })!;
        return dataTable;
    }

    public static bool TableHasColumn(DataRow row, string? columnName) => string.Equals(row["ColumnName"].ToString(), columnName, StringComparison.InvariantCultureIgnoreCase);

}