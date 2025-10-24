using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class DataTableOperations
{
    public static async Task<(int N, string[] PrimaryKeys)> DeleteMissingRowsFromOriginalTableAsync(
        this IDapperContext dapperContext, DataTable originalTable, DataTable updatedTable, string? tableName = null)
    {
        var primaryKeys = EnsurePrimaryKeys(dapperContext, originalTable, updatedTable, tableName);
        string[] columnNames = originalTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        string whereClause = string.Empty;
        object?[] rowValues = new object[originalTable.Columns.Count];
        int n = 0;
        var deleteStatement = string.Empty;
        string[] primaryKeyNames = dapperContext.GetPrimaryKeyColumnNames(originalTable.TableName).ToArray();
        updatedTable.PrimaryKey = primaryKeyNames.Select(i => updatedTable.Columns[i]).ToArray();
        object[] primaryKeyValues = new object[primaryKeyNames.Length];
        for (var index = 0; index < originalTable.Rows.Count; index++)
        {
            var dataRow = originalTable.Rows[index];
            for (var i = 0; i < primaryKeyNames.Length; i++)
            {
                primaryKeyValues[i] = dataRow[primaryKeyNames[i]];
            }

            DataRow? row = updatedTable.Rows.Find(primaryKeyValues);

            if (row == null)
            {
                (var statement, rowValues) = dapperContext.ToDeleteStatement(dataRow, null, rowValues,
                    columnNames, whereClause, string.IsNullOrEmpty(deleteStatement), primaryKeyNames);
                if (!string.IsNullOrEmpty(statement))
                {
                    deleteStatement = statement;
                }
                var dataAsync = await dapperContext.SetDataAsync(deleteStatement, rowValues);
                if (dataAsync != 1)
                {
                    throw new DBConcurrencyException("Optimistic locking violated");
                }
                n += dataAsync;
                dataRow.Delete();
                index--;
            }
        }

        originalTable.AcceptChanges();
        return (n, primaryKeys);
    }

    internal static string[] EnsurePrimaryKeys(IDapperContext dapperContext, DataTable originalTable, DataTable? updatedTable,
        string? tableName)
    {
        string[] primaryKeys;
        if (originalTable.PrimaryKey.Length == 0 || updatedTable?.PrimaryKey.Length == 0)
        {
            primaryKeys = dapperContext.SetPrimaryKeysToTables(tableName, originalTable, updatedTable);
        }
        else
        {
            primaryKeys = originalTable.PrimaryKey.Select(pk => pk.ColumnName).ToArray();
        }

        return primaryKeys;
    }

    public static async Task<int> ProcessUpdatedAndInsertedRowsAsync(this IDapperContext dapperContext,
        DataTable originalTable, DataTable updatedTable, string? tableName, string[]? primaryKeys = null, int n = 0)
    {
        primaryKeys ??= EnsurePrimaryKeys(dapperContext, originalTable, updatedTable, tableName);
        primaryKeys ??= dapperContext.GetPrimaryKeyColumnNames(tableName).ToArray();
        object?[] keyValues = new object[primaryKeys.Length];
        var insertStatement = string.Empty;
        var updateStatement = string.Empty;
        for (var index = 0; index < updatedTable.Rows.Count; index++)
        {
            var dataRow = updatedTable.Rows[index];
            keyValues = dataRow.GetRowValues(primaryKeys, keyValues);
            DataRow row = originalTable.Rows.Find(keyValues);
            if (row != null)
            {
                if (!dataRow.RowsAreEqual(row))
                {
                    var (statement, updateValues) = dapperContext.ToUpdateStatement(row, dataRow, primaryKeys,
                        tableName, string.IsNullOrEmpty(updateStatement), true);
                    if (!string.IsNullOrEmpty(statement))
                    {
                        updateStatement = statement;
                    }
                    var dataAsync = await dapperContext.SetDataAsync(updateStatement, updateValues);
                    if (dataAsync != 1)
                    {
                        throw new DBConcurrencyException("Optimistic locking violated");
                    }
                    n += dataAsync;
                }
            }
            else
            {
                (insertStatement, var insertValues) = dapperContext.ToInsertStatement(dataRow, insertStatement, tableName);
                var dataAsync = await dapperContext.SetDataAsync(insertStatement, insertValues);
                if (dataAsync != 1)
                {
                    throw new DBConcurrencyException("Optimistic locking violated");
                }
                n += dataAsync;
            }
        }

        return n;
    }

    public static string[] SetPrimaryKeysToTables(this IDapperContext dapperContext, string? tableName, DataTable table)
    {
        return SetPrimaryKeysToTables(dapperContext, tableName, table, null);
    } 
    
    internal static string[] SetPrimaryKeysToTables(this IDapperContext dapperContext, string? tableName, DataTable originalTable, 
        DataTable? updatedTable)
    {
        var primaryKeys = dapperContext.GetPrimaryKeyColumnNames(tableName ?? originalTable.TableName).ToArray();
        originalTable.PrimaryKey = primaryKeys
            .Select(pk => originalTable.Columns[pk])
            .ToArray();
        if (updatedTable != null)
        {
            updatedTable.PrimaryKey = primaryKeys
                .Select(pk => updatedTable.Columns[pk])
                .ToArray();
        }

        return primaryKeys;
    }

}