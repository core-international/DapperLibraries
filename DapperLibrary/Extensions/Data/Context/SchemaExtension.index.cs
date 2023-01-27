using System;
using System.Data;
using System.Linq;
using System.Reflection;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SchemaExtension
{
    public static bool GetAllowDbNull(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<bool>("AllowDBNull");
    }

    public static string GetColumnName(this DapperContext dapperContext, string tableName, int index)
    {
        var commandText = $"select * from {tableName.EncloseInIdentifiers()} where 0=1";
        using var dataReader = dapperContext.GetDataReader(commandText);
        return dataReader.GetName(index);
    }

    public static int GetColumnOrdinal(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<int>("ColumnOrdinal");
    }

    public static int GetColumnSize(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<int>("ColumnOrdinal");
    }

    public static Type GetColumnType(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<Type>("DataType");
    }

    public static short GetNumericPrecision(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<short>("NumericPrecision");
    }

    public static short GetNumericScale(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<short>("NumericScale");
    }

    public static Enum GetProviderType(this DapperContext dapperContext, string tableName, int index)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);
        var columnName = GetColumnName(dapperContext, tableName, index);
        return dataTable.Rows.Cast<DataRow>()
            .FirstOrDefault(row => row["ColumnName"].ToString().ToLower() == columnName.ToLower())!
            .Field<Enum>("ProviderType");
    }
}