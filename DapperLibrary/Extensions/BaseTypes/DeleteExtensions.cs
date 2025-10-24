using System;
using System.Data;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;

namespace DapperLibrary.BaseTypes;

public static class DeleteExtensions
{
    public static (string Sql, object?[] Parameters) ToDeleteStatement(
        this IDapperContext context,
        DataRow rowOriginal, bool generateStatement = true,
        string? tableName = null,
        params string[] primaryKeys)
    {
        return ToDeleteStatement(context, rowOriginal, tableName, null, null, null, 
            generateStatement, primaryKeys);
    }

    internal static (string Sql, object?[] Parameters) ToDeleteStatement(this IDapperContext context, DataRow rowOriginal,
        string? tableName, object?[]? rowValues, string[]? columnNames, string? whereClause, bool generateStatement,
        string[] primaryKeys)
    {
        if (rowOriginal == null)
            throw new ArgumentNullException(nameof(rowOriginal));
        if (rowOriginal.Table == null)
            throw new ArgumentException("Both rows must belong to a DataTable.");
        tableName ??= rowOriginal.Table.TableName;
        if (tableName.IsNullOrWhiteSpace())
            throw new ArgumentException("Table name is required (either from DataTable.TableName or parameter).");
        whereClause ??= string.Empty;
        columnNames ??= rowOriginal.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        rowValues ??= new object?[rowOriginal.Table.Columns.Count];
        rowValues = rowOriginal.GetRowValues(columnNames, rowValues);

        string commandText = string.Empty;
        if (generateStatement)
        {
            whereClause = context.GetWhereByColumnNames(rowOriginal.Table, whereClause, primaryKeys);
            commandText = $"DELETE FROM {context.EncloseInIdentifiers(tableName)} WHERE {whereClause}";
        }

        return (commandText, rowValues);
    }
}