using System.Collections.Generic;
using System.Data;
using CoreLibrary.Utility.Conversion;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Base;

internal static class CollectionWrapperByNameHelper
{
    public static bool CompareRows(CollectionWrapperByName<DataColumn> sourceDataTableColumns, DataTable origRowTbl,
        CollectionWrapper<DataRow> sourceDataTableRows, int rowIndex, Dictionary<string, bool> allowDbNulls)
    {
        var toUpdate = false;
        for (var i = 0; i < sourceDataTableColumns.Count; i++)
        {
            if (DbConvertUtility.Instance.Compare(sourceDataTableColumns[origRowTbl.Columns[i].ColumnName].DataType,
                    allowDbNulls[origRowTbl.Columns[i].ColumnName],
                    origRowTbl.Rows[0][origRowTbl.Columns[i].ColumnName],
                    sourceDataTableRows[rowIndex][origRowTbl.Columns[i].ColumnName]) != 0)
            {
                toUpdate = true;
                break;
            }
        }

        return toUpdate;
    }
}