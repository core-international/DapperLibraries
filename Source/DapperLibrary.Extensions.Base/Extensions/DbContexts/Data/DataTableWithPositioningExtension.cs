using System.Data;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts;

public static class DataTableWithPositioningExtension
{
    public static DataTableWithPositioning ToDataTableWithPositioning(this IDapperContext database, 
        DataTable table)
    {
        return new DataTableWithPositioning(database, table);
    }
}