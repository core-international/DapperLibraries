using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class DataTableWithPositioningExtension
{
    public static DataTableWithPositioning ToDataTableWithPositioning(this IDapperContext database, DataTable table)
    {
        return new DataTableWithPositioning(database, table);
    }
}