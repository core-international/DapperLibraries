using System;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;

namespace DapperLibrary.Extensions.Data.Context
{
    public static class IdentityColumnExtension
    {
        public static string? GetIdentityColumn(this DapperContext dapperContext, string tableName)
        {
            using var dataReader = dapperContext.GetDataReader($"select * from {tableName.EncloseInIdentifiers()} where 0=1");

            DataTable dataTable = dataReader.GetSchemaTable()!;

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                DataRow tableRow = dataTable.Rows[i];

                //find the identity
                if (Convert.ToBoolean(tableRow["IsIdentity"] == DBNull.Value ? false : tableRow["IsIdentity"]))
                {
                    return tableRow["ColumnName"].ToString();
                }
            }

            return null;
        }

    }
}
