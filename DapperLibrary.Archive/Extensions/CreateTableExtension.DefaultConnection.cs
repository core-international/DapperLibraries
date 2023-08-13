using System.Data;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class CreateTableExtension
{
    public static (int AffectedRows, string? SqlStatement) CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(
            dapperContext.ConnectionStringToRead, table,
            conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger,
            progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static string CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable? dataTable, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize,
            emptyTable,
            archiveSetting, tableArchiver, logger, progressNotifier);
    }
}