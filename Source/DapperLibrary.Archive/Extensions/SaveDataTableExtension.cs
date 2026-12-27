using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Archive;

public static partial class SaveDataTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public (int AffectedRows, string? SqlStatement) SaveDataTable(DataTable table,
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
            ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize, bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.SaveDataTableAsync(table, rowPreProcessor,
                primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize, addDateSuffix));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<(int AffectedRows, string? SqlStatement)> SaveDataTableAsync(DataTable table,
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
            ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize, bool addDateSuffix = false)
        {
            var n = 0;
            (int AffectedRows, string? SqlStatement) saved = default;
            try
            {
                customConnection.Context.DatabaseModel.Logger?.LogInformation($"Saving worksheet: '{table.TableName}' ");
                saved = await customConnection.CreateOrEmptyOriginalAndSaveTableAsync(table, 
                    ConflictOption.OverwriteChanges, primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize, 
                    rowPreProcessor, addDateSuffix);
                if (saved.AffectedRows >= 0)
                {
                    n += saved.AffectedRows;
                }
            }
            catch (Exception e)
            {
                if (customConnection.Context.DatabaseModel.Logger != null)
                {
                    customConnection.Context.DatabaseModel.Logger.LogError(e, e.Message);
                    return (-1, saved.SqlStatement);
                }

                throw;
            }

            return (n, saved.SqlStatement);
        }
    }
}