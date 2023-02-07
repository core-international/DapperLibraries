using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Statements
{
    public static class SaveChangesInDataTable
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
}