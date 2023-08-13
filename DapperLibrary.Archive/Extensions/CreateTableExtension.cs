using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class CreateTableExtension
{
    public static string CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier);
    }

    public static (int AffectedRows, string? SqlStatement) CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext context,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger,
            progressNotifier, rowPreProcessor, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

}