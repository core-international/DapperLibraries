#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System.Collections.Generic;
using DapperLibrary.Base;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions;

internal static class CollectionWrapperByNameExtension
{
    public static bool CompareRows(this CollectionWrapperByName<DataColumn>? sourceDataTableColumns,
        DataTable? origRowTbl,
        CollectionWrapper<DataRow>? sourceDataTableRows, int rowIndex, Dictionary<string, bool>? allowDbNulls)
    {
        return CollectionWrapperByNameHelper.CompareRows(sourceDataTableColumns, origRowTbl, sourceDataTableRows, rowIndex, allowDbNulls);
    }
}