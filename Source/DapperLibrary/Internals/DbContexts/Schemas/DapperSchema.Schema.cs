using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public string[] GetColumnNames(string connectionStringName, string? tableName)
    {
        var columnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_ColumnNames",
            () =>
            {
                var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

                return schemaTable.Rows.Cast<DataRow>().Select(c => c.Field<string>(
                    "ColumnName")).ToArray();
            });
        return columnNames!;
    }

    public int GetIdentityColumnIndex(string connectionStringName, string? tableName)
    {
        var identityColumnIndex = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_IdentityColumnIndex",
            () =>
            {
                var returnValue = -1;
                var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

                for (var i = 0; i < schemaTable.Rows.Count; i++)
                {
                    var tableRow = schemaTable.Rows[i];

                    if (Convert.ToBoolean((bool)(tableRow["IsIdentity"] == DBNull.Value ? false :
                            tableRow["IsIdentity"])))
                    {
                        returnValue = i;
                    }
                }

                return returnValue;
            });
        return identityColumnIndex;
    }

    public string? GetIdentityColumn(string? connectionStringName, string tableName)
    {
        var identityColumn = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_IdentityColumn",
            () =>
            {
                string? returnValue = null;
                var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

                for (var i = 0; i < schemaTable.Rows.Count; i++)
                {
                    var tableRow = schemaTable.Rows[i];

                    if (Convert.ToBoolean((bool)(tableRow["IsIdentity"] == DBNull.Value ? false :
                            tableRow["IsIdentity"])))
                    {
                        returnValue = tableRow["ColumnName"].ToString();
                        break;
                    }
                }

                return returnValue;
            });
        return identityColumn;
    }

    public string[] GetPrimaryKeyColumnNames(string connectionStringName, string? tableName)
    {
        var primaryKeyColumnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_PrimaryKeyColumnNames",
            () =>
            {
                var schemaTable = GetSchemaTable(connectionStringName, tableName, out _);

                var dataRows = schemaTable.Rows.Cast<DataRow>().ToArray();
                return dataRows.Where(c => c["IsKey"].ConvertTo<bool>())
                    .Select(c => c.Field<string>("ColumnName")).ToArray();
            });
        return primaryKeyColumnNames!;
    }

    public SchemaTable[] GetSchemaTable(string connectionStringName, string? tableName)
    {
        var schemaTables = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_SchemaTable",
            () =>
            {
                var schemaTable = dapperContext.DapperSchema.GetSchemaTable(connectionStringName, tableName, out _);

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

    public string[] GetTableNames(string connectionStringName)
    {
        var tableNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings[connectionStringName].ConnectionString}_TableNames",
            () =>
            {
                var connection = dapperContext.CreateConnection(connectionStringName);
                var wasClosed = connection.State != ConnectionState.Open;
                if (wasClosed)
                {
                    connection.OpenConnection();
                }

                try
                {
                    // The "Tables" collection is the only table listing every ADO.NET provider is
                    // required to expose, but neither its column order nor its column names are
                    // fixed, so the name and type columns are located by inspection rather than by
                    // ordinal - the same heuristic DbConnection.TableExistsAsync already relies on.
                    var schemaTable = connection.GetSchema("Tables");
                    var columnNames = schemaTable.Columns.Cast<DataColumn>()
                        .Select(c => c.ColumnName?.ToLowerInvariant() ?? string.Empty).ToList();

                    var nameColumnIndex = FindTableNameColumnIndex(columnNames);
                    if (nameColumnIndex == -1)
                    {
                        return new string[0];
                    }

                    var typeColumnIndex = columnNames.FindIndex(c => c.Contains("type"));

                    return schemaTable.Rows.Cast<DataRow>()
                        .Where(row => typeColumnIndex == -1 || !IsView(row[typeColumnIndex]))
                        .Select(row => Convert.ToString(row.GetValue(nameColumnIndex)))
                        .Where(name => !name.IsNullOrWhiteSpace())
                        .ToArray()!;
                }
                finally
                {
                    if (wasClosed)
                    {
                        connection.CloseConnection();
                    }
                }
            });
        return tableNames ?? new string[0];
    }

    private static int FindTableNameColumnIndex(List<string> columnNames)
    {
        var index = columnNames.FindIndex(c => c.Contains("table") && c.Contains("name"));
        if (index == -1)
        {
            index = columnNames.FindIndex(c => c.Contains("table"));
        }

        return index == -1 ? columnNames.FindIndex(c => c.Contains("name")) : index;
    }

    private static bool IsView(object? tableType)
    {
        return tableType != null && tableType != DBNull.Value &&
               Convert.ToString(tableType)!.ToLowerInvariant().Contains("view");
    }

    public string[] GetUniqueKeyColumnNames(string connectionStringName, string? tableName)
    {
        var uniqueKeyColumnNames = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings.Current.ConnectionString}_{tableName}_UniqueKeyColumnNames",
            () =>
            {
                var dataTable = GetSchemaTable(connectionStringName,tableName, out _);

                return dataTable.Rows.Cast<DataRow>().Where(c => c.Field<bool>("IsUnique"))
                    .Select(c => c.Field<string>("ColumnName")).ToArray();
            });
        return uniqueKeyColumnNames!;
    }
}
