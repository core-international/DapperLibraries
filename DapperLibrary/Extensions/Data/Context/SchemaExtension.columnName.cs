using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SchemaExtension
{
    public static bool GetAllowDbNull(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<bool>("AllowDBNull");
    }

    public static int GetColumnOrdinal(this DapperContext dapperContext, string tableName, string? columnName)
    {
        if (columnName.IsNullOrWhiteSpace())
        {
            return -1;
        }

        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<int>("ColumnOrdinal");
    }

    public static int GetColumnSize(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<int>("ColumnSize");
    }

    public static Type GetColumnType(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<Type>("DataType");
    }

    public static short GetNumericPrecision(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<short>("NumericPrecision");
    }

    public static short GetNumericScale(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<short>("NumericScale");
    }

    public static Enum GetProviderType(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => SchemaHelper.TableHasColumn(row, columnName))!
            .Field<Enum>("ProviderType");
    }
}