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
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<bool>("AllowDBNull");
    }

    public static int GetColumnOrdinal(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<int>("ColumnOrdinal");
    }

    public static int GetColumnSize(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<int>("ColumnSize");
    }

    public static Type GetColumnType(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<Type>("DataType");
    }

    public static short GetNumericPrecision(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<short>("NumericPrecision");
    }

    public static short GetNumericScale(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<short>("NumericScale");
    }

    public static Enum GetProviderType(this DapperContext dapperContext, string tableName, string columnName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<Enum>("ProviderType");
    }
}