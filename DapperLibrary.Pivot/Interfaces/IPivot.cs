using System.Collections.Generic;
using System.Data;

namespace DapperLibrary;

public interface IPivot
{
    string? CountColumnName { get; }

    DataTable? Pivot(DataTable? sourceDatatable,
        Dictionary<string, string[]>? columnsWithDataToPivot, params string[] columnsAsPivotPrimaryKey);

}