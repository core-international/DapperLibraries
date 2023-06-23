using System.Collections.Generic;
using System.Data;
using DapperLibrary.Internals.Base;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Extensions;

internal static class CollectionWrapperByNameExtension
{
    public static bool CompareRows(this CollectionWrapperByName<DataColumn> sourceDataTableColumns,
        DataTable origRowTbl,
        CollectionWrapper<DataRow> sourceDataTableRows, int rowIndex, Dictionary<string, bool> allowDbNulls)
    {
        return CollectionWrapperByNameHelper.CompareRows(sourceDataTableColumns, origRowTbl, sourceDataTableRows, rowIndex, allowDbNulls);
    }
}