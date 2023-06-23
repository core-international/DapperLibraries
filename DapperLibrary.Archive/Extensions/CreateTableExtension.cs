using System.Data;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateTableExtension
{
    public static string CreateOrEmptyDatabaseTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier);
    }

    public static (int, string) CreateOrEmptyOriginalAndSaveDataTableWithConnection(this DapperContext context,
        string connectionStringName, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.RunAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName, table,
            conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger,
            progressNotifier, rowPreProcessor, addDateSuffix)).WaitForTask();
    }

}