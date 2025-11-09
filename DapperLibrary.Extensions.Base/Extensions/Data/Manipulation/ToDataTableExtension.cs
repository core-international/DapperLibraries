using System.Collections.Generic;
using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class ToDataTableExtension
{
    extension<T>(IEnumerable<T> items)
    {
        public DataTable ToDataTable()
        {
            return ToDataTableExtensionInternal.ToDataTable(items, string.Empty);
        }

        public DataTable ToDataTable(string? tableName)
        {
            return ToDataTableExtensionInternal.ToDataTable(items, tableName);
        }
    }
}