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
using CoreLibrary.Utility.Conversion;
using DapperLibrary.Model;

namespace DapperLibrary.Base;

internal static class CollectionWrapperByNameHelper
{
    public static bool CompareRows(CollectionByName<DataColumn>? sourceDataTableColumns, 
        DataTable? origRowTbl, CollectionWrapper<DataRow>? sourceDataTableRows, int rowIndex, 
        Dictionary<string, bool>? allowDbNulls)
    {
        var toUpdate = false;
        for (var i = 0; i < sourceDataTableColumns?.Count; i++)
        {
            if (sourceDataTableRows != null && allowDbNulls != null && origRowTbl != null && 
                DbConvertUtility.Instance.Compare(sourceDataTableColumns[
                                                                            origRowTbl.Columns[i].ColumnName
                                                                        ].DataType,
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