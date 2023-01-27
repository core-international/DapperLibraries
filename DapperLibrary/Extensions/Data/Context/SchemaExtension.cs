using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SchemaExtension
{
    public static IEnumerable<string> GetColumnNames(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>().Select(c => c.Field<string>("ColumnName"));
    }

    public static IEnumerable<string> GetPrimaryKeyColumnNames(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>().Where(c=>c.Field<bool>("IsKey")).Select(c => c.Field<string>("ColumnName"));
    }

    public static IEnumerable<string> GetUniqueKeyColumnNames(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        return dataTable.Rows.Cast<DataRow>().Where(c=>c.Field<bool>("IsUnique")).Select(c => c.Field<string>("ColumnName"));
    }

    public static string? GetIdentityColumn(this DapperContext dapperContext, string tableName)
    {
        var dataTable = dapperContext.GetSchemaTable(tableName, out _);

        for (var i = 0; i < dataTable.Rows.Count; i++)
        {
            var tableRow = dataTable.Rows[i];

            //find the identity
            if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
            {
                return tableRow["ColumnName"].ToString();
            }
        }

        return null;
    }
}