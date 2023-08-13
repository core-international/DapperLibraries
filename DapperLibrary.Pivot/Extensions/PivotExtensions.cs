using System.Collections.Generic;
using System.Data;

namespace DapperLibrary;

public static class PivotExtensions
{
    public static DataTable? Pivot(this DataTable? sourceDatatable,
        params string[] columnsAsPivotPrimaryKey)
    {
        return DapperLibrary.Pivot.CreateInstance().Pivot(sourceDatatable, null, columnsAsPivotPrimaryKey);
    }

    public static DataTable? Pivot(this DataTable? dataTable, string[] columnsWithDataToPivot, params string[] columnsAsPivotPrimaryKey)
    {
        return DapperLibrary.Pivot.CreateInstance()
            .Pivot(dataTable, new Dictionary<string, string[]> { { "*", columnsWithDataToPivot } }, columnsAsPivotPrimaryKey);
    }
}