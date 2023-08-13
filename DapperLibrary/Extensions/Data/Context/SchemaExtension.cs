using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.BaseTypes;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.Data.Context;

public static partial class SchemaExtension
{
    public static IEnumerable<string> GetColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>().Select(c => c.Field<string>("ColumnName"));
    }

    public static int GetIdentityColumnIndex(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        for (var i = 0; i < schemaTable.Rows.Count; i++)
        {
            var tableRow = schemaTable.Rows[i];

            if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
            {
                return i;
            }
        }

        return -1;
    }

    public static string? GetIdentityColumn(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        for (var i = 0; i < schemaTable.Rows.Count; i++)
        {
            var tableRow = schemaTable.Rows[i];

            if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
            {
                return tableRow["ColumnName"].ToString();
            }
        }

        return null;
    }

    public static IEnumerable<string> GetPrimaryKeyColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>().Where(c => c.Field<bool>("IsKey"))
            .Select(c => c.Field<string>("ColumnName"));
    }

    public static SchemaTable[] GetSchemaTable(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

        return schemaTable.Rows.Cast<DataRow>().Select(row => new SchemaTable(
            Convert.ToString(row.GetValue("ColumnName")),
            Convert.ToInt32(row.GetValue("ColumnOrdinal")),
            Convert.ToInt32(row.GetValue("ColumnSize")),
            Convert.ToInt32(row.GetValue("NumericPrecision")),
            Convert.ToInt32(row.GetValue("NumericScale")),
            (Type)row.GetValue("DataType")!,
            Convert.ToString(row.GetValue("ProviderType")),
            Convert.ToBoolean(row.GetValue("IsLong")),
            Convert.ToBoolean(row.GetValue("AllowDBNull")),
            Convert.ToBoolean(row.GetValue("IsReadOnly")),
            Convert.ToBoolean(row.GetValue("IsRowVersion")),
            Convert.ToBoolean(row.GetValue("IsUnique")),
            Convert.ToBoolean(row.GetValue("IsKey")),
            Convert.ToBoolean(row.GetValue("IsAutoIncrement")),
            Convert.ToString(row.GetValue("BaseSchemaName")),
            Convert.ToString(row.GetValue("BaseCatalogName")),
            Convert.ToString(row.GetValue("BaseTableName")),
            Convert.ToString(row.GetValue("BaseColumnName"))
        )).OrderBy(r => r.ColumnOrdinal).ToArray();
    }

    public static IEnumerable<string> GetUniqueKeyColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>().Where(c => c.Field<bool>("IsUnique"))
            .Select(c => c.Field<string>("ColumnName"));
    }
}