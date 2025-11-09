using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public bool GetAllowDbNull(string? tableName, int index)
    {
        var columnName = GetColumnName(tableName, index);
        return columnName != null && GetAllowDbNull(tableName, columnName);
    }

    public bool[] GetAllowDbNulls(string? tableName)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        return dataTable.Rows.Cast<DataRow>()
            .Select(r => r.Field<bool>("AllowDBNull")).ToArray();
    }

    public string? GetColumnName(string? tableName, int index)
    {
        var commandText = $"select * from {dapperContext.DatabaseModel.EncloseInIdentifiers(tableName)} where 0=1";
        using var dataReader = dapperContext.Operations.GetDataReader(commandText);
        return dataReader?.GetName(index);
    }

    public int GetColumnOrdinal(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public int GetColumnSize(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnSize");
    }

    public int[] GetColumnSizes(string? tableName)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        return dataTable.Rows.Cast<DataRow>().Select(r => r.Field<int>("ColumnSize")).ToArray();
    }

    public Type GetColumnType(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Type>("DataType");
    }

    public Type[] GetColumnTypes(string? tableName)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var types = new Type[dataTable.Rows.Count];
        for (var i = 0; i < types.Length; i++)
        {
            types[i] = (Type)dataTable.Rows[i]["DataType"];
        }
        return types;
    }

    public short GetNumericPrecision(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericPrecision");
    }

    public short GetNumericScale(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericScale");
    }

    public Enum GetProviderType(string? tableName, int index)
    {
        var dataTable = GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Enum>("ProviderType");
    }
}
