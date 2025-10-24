using System;
using System.Data;
using System.Linq;
using DapperLibrary.BaseTypes;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.Data.Context;

public static partial class SchemaExtension
{
    public static string[] GetColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var columnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_ColumnNames",
            () =>
            {
                var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

                return schemaTable.Rows.Cast<DataRow>().Select(c => c.Field<string>("ColumnName")).ToArray();
            });
        return columnNames!;
    }

    public static int GetIdentityColumnIndex(this IDapperContext dapperContext, string? tableName)
    {
        var identityColumnIndex = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_IdentityColumnIndex",
            () =>
            {
                var returnValue = -1;
                var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

                for (var i = 0; i < schemaTable.Rows.Count; i++)
                {
                    var tableRow = schemaTable.Rows[i];

                    if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
                    {
                        returnValue = i;
                    }
                }

                return returnValue;
            });
        return identityColumnIndex;
    }

    public static string? GetIdentityColumn(this IDapperContext dapperContext, string? tableName)
    {
        var identityColumn = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_IdentityColumn",
            () =>
            {
                string? returnValue = null;
                var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

                for (var i = 0; i < schemaTable.Rows.Count; i++)
                {
                    var tableRow = schemaTable.Rows[i];

                    if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
                    {
                        returnValue = tableRow["ColumnName"].ToString();
                        break;
                    }
                }

                return returnValue;
            });
        return identityColumn;
    }

    public static string[] GetPrimaryKeyColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var primaryKeyColumnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_PrimaryKeyColumnNames",
            () =>
            {
                var schemaTable = dapperContext.GetSchemaTable(tableName, out _);

                return schemaTable.Rows.Cast<DataRow>().Where(c => c.Field<bool>("IsKey"))
                    .Select(c => c.Field<string>("ColumnName")).ToArray();
            });
        return primaryKeyColumnNames!;
    }

    public static SchemaTable[] GetSchemaTable(this IDapperContext dapperContext, string? tableName)
    {
        var schemaTables = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_SchemaTable",
            () =>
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
            });
        return schemaTables!;
    }

    public static string[] GetUniqueKeyColumnNames(this IDapperContext dapperContext, string? tableName)
    {
        var uniqueKeyColumnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_UniqueKeyColumnNames",
            () =>
            {
                var dataTable = dapperContext.GetSchemaTable(tableName, out _);

                return dataTable.Rows.Cast<DataRow>().Where(c => c.Field<bool>("IsUnique"))
                    .Select(c => c.Field<string>("ColumnName")).ToArray();
            });
        return uniqueKeyColumnNames!;
    }
}