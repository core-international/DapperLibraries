using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts.DataRows;
using DapperLibrary.DbContexts.Update;

namespace DapperLibrary.DbContexts.Data;

internal static class DataTableOperationsInternal
{
    extension(IDapperContext context)
    {
        public async Task<(int N, string[] PrimaryKeys)> DeleteMissingRowsFromOriginalTableAsync(DataTable originalTable, DataTable updatedTable,
            string? tableName)
        {
            var primaryKeys = EnsurePrimaryKeys(context, originalTable, updatedTable, tableName);
            var columnNames = originalTable.Columns.Cast<DataColumn>().Select(c =>
                c.ColumnName).ToArray();
            var whereClause = string.Empty;
            object?[] rowValues = new object[originalTable.Columns.Count];
            var n = 0;
            var deleteStatement = string.Empty;
            var primaryKeyNames = ((DapperContext)context).DapperSchema.GetPrimaryKeyColumnNames(originalTable.TableName).ToArray();
            if (primaryKeyNames.Length == 0)
            {
                primaryKeyNames = originalTable.PrimaryKey.Select(p => p.ColumnName).ToArray();
            }
            updatedTable.PrimaryKey = primaryKeyNames.Select(i => updatedTable.Columns[i]).ToArray();
            var primaryKeyValues = new object[primaryKeyNames.Length];
            for (var index = 0; index < originalTable.Rows.Count; index++)
            {
                var dataRow = originalTable.Rows[index];
                for (var i = 0; i < primaryKeyNames.Length; i++)
                {
                    primaryKeyValues[i] = dataRow[primaryKeyNames[i]];
                }

                var row = updatedTable.Rows.Find(primaryKeyValues);

                if (row == null)
                {
                    (var statement, rowValues) = context.ToDeleteStatement(dataRow, null,
                        rowValues, columnNames, whereClause, string.IsNullOrEmpty(deleteStatement),
                        primaryKeyNames);
                    if (!string.IsNullOrEmpty(statement))
                    {
                        deleteStatement = statement;
                    }
                    var dataAsync = await ((DapperContext)context).Operations.SetDataAsync(deleteStatement, rowValues);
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

        public async Task<int> ProcessUpdatedAndInsertedRowsAsync(DataTable originalTable,
            DataTable updatedTable, string? tableName, string[]? primaryKeys = null, int n = 0)
        {
            primaryKeys ??= DataTableOperationsInternal.EnsurePrimaryKeys(context, originalTable, updatedTable, tableName);
            primaryKeys ??= ((DapperContext)context).DapperSchema.GetPrimaryKeyColumnNames(tableName).ToArray();
            object?[] keyValues = new object[primaryKeys.Length];
            var insertStatement = string.Empty;
            var updateStatement = string.Empty;
            for (var index = 0; index < updatedTable.Rows.Count; index++)
            {
                var dataRow = updatedTable.Rows[index];
                keyValues = dataRow.GetRowValues(primaryKeys, keyValues);
                var row = originalTable.Rows.Find(keyValues);
                if (row != null)
                {
                    if (!dataRow.RowsAreEqual(row))
                    {
                        var (statement, updateValues) = context.ToUpdateStatement(row,
                            dataRow, primaryKeys, tableName,
                            string.IsNullOrEmpty(updateStatement), true);
                        if (!string.IsNullOrEmpty(statement))
                        {
                            updateStatement = statement;
                        }
                        var dataAsync = await ((DapperContext)context).Operations.SetDataAsync(updateStatement, updateValues);
                        if (dataAsync != 1)
                        {
                            throw new DBConcurrencyException("Optimistic locking violated");
                        }
                        n += dataAsync;
                    }
                }
                else
                {
                    (insertStatement, var insertValues) = context.ToInsertStatement(dataRow,
                        insertStatement, tableName);
                    var dataAsync = await ((DapperContext)context).Operations.SetDataAsync(insertStatement, insertValues);
                    if (dataAsync != 1)
                    {
                        throw new DBConcurrencyException("Optimistic locking violated");
                    }
                    n += dataAsync;
                }
            }

            return n;
        }

        internal string[] SetPrimaryKeysToTables(string? tableName, DataTable originalTable,
            DataTable? updatedTable)
        {
            var primaryKeys = ((DapperContext)context).DapperSchema.GetPrimaryKeyColumnNames(tableName ??
                                                               originalTable.TableName).ToArray();
            originalTable.PrimaryKey = primaryKeys
                .Select(pk => originalTable.Columns[pk])
                .ToArray();
            updatedTable?.PrimaryKey = primaryKeys
                .Select(pk => updatedTable.Columns[pk])
                .ToArray();

            return primaryKeys;
        }
    }

    public static string[] EnsurePrimaryKeys(IDapperContext dapperContext, DataTable originalTable,
        DataTable? updatedTable, string? tableName)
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


}