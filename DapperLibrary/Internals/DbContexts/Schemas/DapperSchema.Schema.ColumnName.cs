using System;
using System.Data;
using System.Linq;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public bool GetAllowDbNull(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<bool>("AllowDBNull");
    }

    public int GetColumnOrdinal(string connectionStringName, string? tableName, string? columnName)
    {
        if (columnName.IsNullOrWhiteSpace())
        {
            return -1;
        }

        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public int GetColumnSize(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnSize");
    }

    public Type GetColumnType(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Type>("DataType");
    }

    public short GetNumericPrecision(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericPrecision");
    }

    public short GetNumericScale(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericScale");
    }

    public Enum GetProviderType(string connectionStringName, string? tableName, string columnName)
    {
        var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

        return schemaTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Enum>("ProviderType");
    }
}
