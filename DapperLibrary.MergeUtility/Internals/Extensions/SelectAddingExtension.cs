#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using System;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Extensions;

internal static class SelectAddingExtension
{
    extension(DataTable? dataTable)
    {
        public string? ToSelectAdding(bool selectIdentity, bool useIdentityInitializer,
            string beforeStart, string beforeEnd,
            string[] columnNames)
        {
            var select = dataTable.ToSelectStatement(selectIdentity, useIdentityInitializer, columnNames);

            return GetToSelectAdding(dataTable, beforeStart, beforeEnd, select);
        }

        public string? GetToSelectAdding(string beforeStart, string beforeEnd, string select)
        {
            return ToSelectAddingHelper.GetToSelectAdding(dataTable?.TableName ?? String.Empty, beforeStart, beforeEnd, select);
        }
    }
}