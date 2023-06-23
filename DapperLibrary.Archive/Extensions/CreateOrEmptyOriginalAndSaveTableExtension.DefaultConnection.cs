using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateOrEmptyOriginalAndSaveTableExtension
{
    public static (int, string) CreateOrEmptyOriginalAndSaveTable(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext.ConnectionStringToRead,
            table, conflictOption,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static (int, string) CreateOrEmptyOriginalAndSaveTable(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnection(table,
            dapperContext.ConnectionStringToRead, conflictOption, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver,
            logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static Task<(int, string)> CreateOrEmptyOriginalAndSaveTableAsync(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(dapperContext.ConnectionStringToRead,
            table, conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger,
            progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static Task<(int, string)> CreateOrEmptyOriginalAndSaveTableAsync(this DapperContext dapperContext, DataTable table,
        ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table,
            dapperContext.ConnectionStringToRead, conflictOption,
            primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }
}