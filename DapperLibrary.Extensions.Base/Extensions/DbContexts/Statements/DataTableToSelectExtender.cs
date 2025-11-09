using System.Data;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts;

public static class DataTableToSelectExtender
{
    public static string ToSelect(this IDapperContext database, DataTable? dataTable, 
        params string[] columnNames)
    {
        return new DapperContextToSelect(database, dataTable).ToSelect(false, false, columnNames);
    }
}