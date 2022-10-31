#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Internals
{
    internal static class SaveChangesInDataTable
    {
        /// <summary>
        ///     Saves the changes in data table.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="conflictOption">The conflict option.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="progressNotifier">The progress notifier.</param>
        /// <param name="dataTable">The data table.</param>
        /// <returns></returns>
        internal static async Task<int> SaveChangesInDataTableAsync(DapperContext dapperContext,
            string connectionStringName,
            ConflictOption conflictOption, ILogger? logger, IProgressNotifier? progressNotifier, DataTable dataTable)
        {
            var changes = dataTable.GetChanges();
            var hasChanges = changes != null;
            SavingContainer? savingContainer = null;
            if (hasChanges)
            {
                savingContainer = new SavingContainer(changes!.Rows.Count, progressNotifier);
                dapperContext.Factory.RowUpdated += savingContainer.Factory_RowUpdated;
            }

            var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable,
                logger, progressNotifier, false, conflictOption);
            if (savingContainer != null)
            {
                dapperContext.Factory.RowUpdated -= savingContainer.Factory_RowUpdated;
            }

            return saveDataTable;
        }
    }
}