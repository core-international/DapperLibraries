using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Statements;

public static class SaveChangesInDataTable
{
    public static async Task<int> SaveChangesInDataTableAsync(IDapperContext dapperContext,
        string connectionStringName,
        ConflictOption conflictOption, ILogger? logger, IProgressNotifier? progressNotifier, DataTable? dataTable)
    {
        var changes = dataTable?.GetChanges();
        var hasChanges = changes != null;
        int saveDataTable = 0;
        if (hasChanges)
        {
            saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable,
                logger, progressNotifier, false, conflictOption);
        }

        return saveDataTable;
    }
}