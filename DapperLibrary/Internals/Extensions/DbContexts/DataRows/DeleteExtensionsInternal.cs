using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.DataRows;

internal static class DeleteExtensionsInternal
{
    public static (string Sql, object?[] Parameters) ToDeleteStatement(this IDapperContext context,
        System.Data.DataRow rowOriginal,
        string? tableName, object?[]? rowValues, string[]? columnNames, string? whereClause,
        bool generateStatement, string[] primaryKeys)
    {
        if (rowOriginal == null)
            throw new ArgumentNullException(nameof(rowOriginal));
        if (rowOriginal.Table == null)
            throw new ArgumentException("Both rows must belong to a DataTable.");
        tableName ??= rowOriginal.Table.TableName;
        if (tableName.IsNullOrWhiteSpace())
            throw new ArgumentException("Table name is required (either from DataTable.TableName or " +
                                        "parameter).");
        whereClause ??= string.Empty;
        columnNames ??= rowOriginal.Table.Columns.Cast<DataColumn>().Select(c =>
            c.ColumnName).ToArray();
        rowValues ??= new object?[rowOriginal.Table.Columns.Count];
        rowValues = rowOriginal.GetRowValues(columnNames, rowValues);

        var commandText = string.Empty;
        if (generateStatement)
        {
            whereClause = context.GetWhereByColumnNames(rowOriginal.Table, whereClause, primaryKeys);
            commandText = $"DELETE FROM {context.DatabaseModel.EncloseInIdentifiers(tableName)} WHERE {whereClause}";
        }

        return (commandText, rowValues);
    }
}