using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SchemaExtension
{
    public static bool GetAllowDbNull(this DapperContext dapperContext, string tableName, int index)
    {
        var columnName = GetColumnName(dapperContext, tableName, index);
        return columnName != null && GetAllowDbNull(dapperContext, tableName, columnName);
    }

    public static bool[] GetAllowDbNulls(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        return dataTable.Rows.Cast<DataRow>()
            .Select(r=>r.Field<bool>("AllowDBNull")).ToArray();
    }

    public static string? GetColumnName(this DapperContext dapperContext, string tableName, int index)
    {
        var commandText = $"select * from {dapperContext.EncloseInIdentifiers(tableName)} where 0=1";
        using var dataReader = dapperContext.GetDataReader(commandText);
        return dataReader?.GetName(index);
    }

    public static int GetColumnOrdinal(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public static int GetColumnSize(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<int>("ColumnSize");
    }

    public static int[] GetColumnSizes(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        return dataTable.Rows.Cast<DataRow>().Select(r=>r.Field<int>("ColumnSize")).ToArray();
    }

    public static Type GetColumnType(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<Type>("DataType");
    }

    public static Type[] GetColumnTypes(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var types = new Type[dataTable.Rows.Count];
        for (var i = 0; i < types.Length; i++)
        {
            types[i] = (Type)dataTable.Rows[i]["DataType"];
        }
        return types;
    }

    public static short GetNumericPrecision(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<short>("NumericPrecision");
    }

    public static short GetNumericScale(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<short>("NumericScale");
    }

    public static Enum GetProviderType(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<Enum>("ProviderType");
    }
}