using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal static class SaveChangesInDataTableInternal
{
    public static async Task<int> SaveChangesInDataTableAsync(this IDapperContext dapperContext,
        string connectionStringName,
        ConflictOption conflictOption, DataTable? dataTable)
    {
        var changes = dataTable?.GetChanges();
        var hasChanges = changes != null;
        var saveDataTable = 0;
        if (hasChanges)
        {
            saveDataTable = await ((DapperContext)dapperContext)[connectionStringName].SaveDataTableAsync(
                dataTable, false, conflictOption);
        }

        return saveDataTable;
    }
}