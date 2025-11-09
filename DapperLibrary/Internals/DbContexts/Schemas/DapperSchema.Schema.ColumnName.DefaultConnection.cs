using System;
using System.Data;
using System.Linq;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public bool GetAllowDbNull(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<bool>("AllowDBNull");
    }

    public int GetColumnOrdinal(string? tableName, string? columnName)
    {
        if (columnName.IsNullOrWhiteSpace())
        {
            return -1;
        }

        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public int GetColumnSize(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnSize");
    }

    public Type GetColumnType(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Type>("DataType");
    }

    public short GetNumericPrecision(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericPrecision");
    }

    public short GetNumericScale(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericScale");
    }

    public Enum GetProviderType(string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Enum>("ProviderType");
    }
}
