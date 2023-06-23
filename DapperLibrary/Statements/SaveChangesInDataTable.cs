using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Statements;

public static class SaveChangesInDataTable
{
    public static async Task<int> SaveChangesInDataTableAsync(DapperContext dapperContext,
        string connectionStringName,
        ConflictOption conflictOption, ILogger? logger, IProgressNotifier? progressNotifier, DataTable dataTable)
    {
        var changes = dataTable.GetChanges();
        var hasChanges = changes != null;

        var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable,
            logger, progressNotifier, false, conflictOption);

        return saveDataTable;
    }
}