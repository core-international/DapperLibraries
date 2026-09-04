using System;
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
        return GetCachedListing(connectionStringName, "TableNames", () =>
        {
            var tables = GetMetadataCollection(connectionStringName, "Tables");
            var columns = LowerCaseColumnNames(tables);
            var nameIndex = FindColumnIndex(columns,
                new[] { "table", "name" }, new[] { "table" }, new[] { "name" });
            if (nameIndex == -1)
            {
                return EmptyNames;
            }

            // SQL Server reports views in the Tables collection too; a table listing that included
            // them would not be a table listing.
            var typeIndex = FindColumnIndex(columns, new[] { "table", "type" }, new[] { "type" });

            return NamesIn(
                tables.Rows.Cast<DataRow>().Where(row => !IsOfKind(row, typeIndex, "view")),
                nameIndex);
        }) ?? EmptyNames;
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
