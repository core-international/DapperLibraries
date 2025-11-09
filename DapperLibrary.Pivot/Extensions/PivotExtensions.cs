using System.Collections.Generic;
using System.Data;

namespace DapperLibrary;

public static class PivotExtensions
{
    extension(DataTable? dataTable)
    {
        public DataTable? Pivot(params string[] columnsAsPivotPrimaryKey)
        {
            return DapperLibrary.Pivot.CreateInstance().Pivot(dataTable, null, 
                columnsAsPivotPrimaryKey);
        }

        public DataTable? Pivot(string[] columnsWithDataToPivot, params string[] columnsAsPivotPrimaryKey)
        {
            return DapperLibrary.Pivot.CreateInstance()
                .Pivot(dataTable, new Dictionary<string, string[]> { { "*", 
                    columnsWithDataToPivot } }, columnsAsPivotPrimaryKey);
        }
    }
}