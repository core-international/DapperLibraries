using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static partial class SchemaExtension
{
    public static bool GetAllowDbNull(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<bool>("AllowDBNull");
    }

    public static int GetColumnOrdinal(this IDapperContext dapperContext, string? tableName, string? columnName)
    {
        if (columnName.IsNullOrWhiteSpace())
        {
            return -1;
        }

        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public static int GetColumnSize(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnSize");
    }

    public static Type GetColumnType(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Type>("DataType");
    }

    public static short GetNumericPrecision(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericPrecision");
    }

    public static short GetNumericScale(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericScale");
    }

    public static Enum GetProviderType(this IDapperContext dapperContext, string? tableName, string columnName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Enum>("ProviderType");
    }
}