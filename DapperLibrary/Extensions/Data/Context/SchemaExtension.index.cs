using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SchemaExtension
{
    public static bool GetAllowDbNull(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<bool>("AllowDBNull");
    }

    public static string GetColumnName(this DapperContext dapperContext, string tableName, int index)
    {
        var commandText = $"select * from {dapperContext.EncloseInIdentifiers(tableName)} where 0=1";
        using var dataReader = dapperContext.GetDataReader(commandText);
        return dataReader.GetName(index);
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
            .Field<int>("ColumnOrdinal");
    }

    public static Type GetColumnType(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<Type>("DataType");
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