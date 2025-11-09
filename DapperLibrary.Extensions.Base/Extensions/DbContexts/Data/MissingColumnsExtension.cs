using System;
using DapperLibrary.Cache;
using DapperLibrary.Data.Manipulation;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.DbContexts;

public static class MissingColumnsExtension
{
    public static DataTable AddMissingColumns(this IDapperContext database, DataTable dataTable, string? tableName = null)
    {
        if (string.IsNullOrEmpty(tableName))
        {
            tableName = dataTable.TableName ?? string.Empty;
        }

        if (!tableName.IsNullOrEmpty())
        {
#pragma warning disable CS8604 // Possible null reference argument.
            CacheUtility.Instance.RemoveValueFromCacheContaining(tableName,
                (database as DapperContext)?.GetConnectionString());
            var columnNames = database.Schema.ColumnNames[tableName];
#pragma warning restore CS8604 // Possible null reference argument.
            DataTable transformed = dataTable;
            foreach (var column in dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray())
            {
                if (!(columnNames.Contains(column)))
                {
                    // Use the transformed table returned by SetColumnType so the DataColumn passed to AddColumn
                    // has the inferred DataType (SetColumnType returns a new table).
                    transformed = DataColumnTypeInferer.SetColumnType(transformed, column);
                    database.AddColumn(tableName, transformed.Columns[column]);
                }
            }

            return transformed;
        }
        return dataTable;
    }

    public static void AddColumn(this IDapperContext database, string tableName, DataColumn column)
    {
        var sql =
            $"alter table {database.EncloseInIdentifiers(tableName)} add {database.EncloseInIdentifiers(column.ColumnName)} {database.GetDbTypeFromType(column)}";
        database.SetData(sql);
    }
}