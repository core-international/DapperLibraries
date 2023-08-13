using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Manipulation;

public static class DataTableToSelectExtender
{
    public static string ToSelect(this IDapperContext database, DataTable? dataTable, params string[] columnNames)
    {
        return new ToSelectHelper(database, dataTable).ToSelect(false, false, columnNames);
    }
}