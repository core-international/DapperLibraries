using System;
using System.Data;

namespace DapperLibrary.SqlServer.Test.Helpers;

public static class DataTableGetterHelper
{
    public static DataTable? GetDataTable()
    {
        var dataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-","")}");
        dataTable.Columns.Add("A");
        dataTable.Columns.Add("B");
        dataTable.Columns.Add("C");
        dataTable.Columns.Add("D", typeof(double));
        dataTable.Columns.Add("E", typeof(DateTime));
        dataTable.Columns.Add("F", typeof(int));
        var dataRow = dataTable.NewRow();
        dataRow["A"] = "A";
        dataRow["b"] = "B";
        dataRow["c"] = "C";
        dataRow["d"] = 1.0;
        dataRow["e"] = DateTime.Now;
        dataRow["F"] = 1;
        dataTable.Rows.Add(dataRow);
        dataRow = dataTable.NewRow();
        dataRow["A"] = "AA";
        dataRow["b"] = "BB";
        dataRow["c"] = "CC";
        dataTable.Rows.Add(dataRow);
        return dataTable;
    }
}