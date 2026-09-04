using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static class SaveChangesInDataTable
{
    public static Task<int> SaveChangesInDataTableAsync(this IDapperContext dapperContext,
        string connectionStringName,
        ConflictOption conflictOption, DataTable? dataTable)
    {
        return SaveChangesInDataTableInternal.SaveChangesInDataTableAsync(dapperContext, connectionStringName, conflictOption, dataTable);
    }

    public static Task<int> SaveChangesInDataTableAsync(this ICustomConnection customConnection,
        string connectionStringName,
        ConflictOption conflictOption, DataTable? dataTable)
    {
        return SaveChangesInDataTableInternal.SaveChangesInDataTableAsync(customConnection.Context, customConnection.ConnectionStringName, conflictOption, dataTable);
    }
}