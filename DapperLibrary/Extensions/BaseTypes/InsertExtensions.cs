using System;
using System.Data;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;

namespace DapperLibrary.BaseTypes;

public static class InsertExtensions
{
    public static (string Statement, object[] Values) ToInsertStatement(this IDapperContext context, DataRow row,
        string? statement = null, string? tableName = null)
    {
        if (row == null)
            throw new ArgumentNullException(nameof(row));

        if (row.Table == null)
            throw new ArgumentException("DataRow must belong to a DataTable.");

        tableName ??= row.Table.TableName;
        if (tableName.IsNullOrWhiteSpace())
            throw new ArgumentException("Table name is required (either from DataTable.TableName or parameter).");

        var columns = row.Table.Columns.Cast<DataColumn>().Where(c => context.GetIdentityColumn(tableName) != c.ColumnName).ToArray();
        statement = string.IsNullOrEmpty(statement) ? CreateStatement(context, tableName, columns) : statement;
        return (statement!, columns.Select(c => row[c]).ToArray());
    }

    private static string CreateStatement(IDapperContext context, string tableName, DataColumn[] columns)
    {
        var columnNames = string.Join(", ", columns.Select(c => $"{context.EncloseInIdentifiers(c.ColumnName)}").ToArray());
        var values = string.Empty;
        for (var i = 0; i < columns.Length; i++)
        {
            if (!string.IsNullOrEmpty(values))
            {
                values += ", ";
            }
            values += $"{{{i}}}";
        }

        var statement = $"INSERT INTO {context.EncloseInIdentifiers(tableName)} ({columnNames}) VALUES ({values});";
        return statement;
    }
}