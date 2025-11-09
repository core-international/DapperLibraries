using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public bool GetAllowDbNull(string connectionStringName, string? tableName, int index)
    {
        var columnName = GetColumnName(connectionStringName, tableName, index);
        return columnName != null && GetAllowDbNull(tableName, columnName);
    }

    public string? GetColumnName(string connectionStringName, string? tableName, int index)
    {
        var commandText = $"select * from {dapperContext.DatabaseModel.EncloseInIdentifiers(tableName)} where 0=1";
        using var dataReader = dapperContext.ConnectionOperations.GetDataReader(connectionStringName, commandText);
        return dataReader?.GetName(index);
    }

    public bool[] GetAllowDbNulls(string connectionStringName, string? tableName)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        return dataTable.Rows.Cast<DataRow>()
            .Select(r => r.Field<bool>("AllowDBNull")).ToArray();
    }

    public int GetColumnOrdinal(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public int GetColumnSize(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<int>("ColumnSize");
    }

    public int[] GetColumnSizes(string connectionStringName, string? tableName)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        return dataTable.Rows.Cast<DataRow>().Select(r => r.Field<int>("ColumnSize")).ToArray();
    }

    public Type GetColumnType(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Type>("DataType");
    }

    public Type[] GetColumnTypes(string connectionStringName, string? tableName)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var types = new Type[dataTable.Rows.Count];
        for (var i = 0; i < types.Length; i++)
        {
            types[i] = (Type)dataTable.Rows[i]["DataType"];
        }
        return types;
    }

    public short GetNumericPrecision(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericPrecision");
    }

    public short GetNumericScale(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<short>("NumericScale");
    }

    public Enum GetProviderType(string connectionStringName, string? tableName, int index)
    {
        var dataTable = GetSchemaTable(connectionStringName, tableName, out _);
        var columnName = GetColumnName(tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row.SchemaTableRowHasColumn(columnName))!
            .Field<Enum>("ProviderType");
    }
}
