using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public string? CreateOrEmptyDatabaseTable(string connectionStringName,
            DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize)
        {
            return CreateOrEmptyTableExtension.CreateOrEmptyTable(customConnection, dataTable,
                primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize);
        }

        public (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveDataTable(
            DataTable table, ConflictOption conflictOption, int primaryKeySize,
            bool emptyTable, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() =>
                customConnection.CreateOrEmptyOriginalAndSaveTableAsync(table,
                    conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize,
                    rowPreProcessor, addDateSuffix));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }
    }
}