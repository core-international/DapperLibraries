using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Progress;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SaveDataTable(DataTable? dataTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool logSavedRows = false, ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return SaveDataTableWithConnection(ConnectionStringToRead, dataTable, logger, progressNotifier, logSavedRows,
            conflictOption, rowUpdatedHandler);
    }

    public virtual int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return SaveDataTableWithConnection(table, ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }

    public virtual Task<int> SaveDataTableAsync(string connectionStringName, DataTable? dataTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return SaveDataTableWithConnectionAsync(connectionStringName, dataTable, logger, progressNotifier, logSavedRows,
            conflictOption, rowUpdatedHandler);
    }

    public virtual Task<int> SaveDataTableAsync(DataTable? dataTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return SaveDataTableWithConnectionAsync(ConnectionStringToRead, dataTable, logger, progressNotifier,
            logSavedRows, conflictOption, rowUpdatedHandler);
    }

    public virtual Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return SaveDataTableWithConnectionAsync(table, ConnectionStringToRead, rowPreProcessor, primaryKeySize,
            emptyTable, logger, progressNotifier, addDateSuffix);
    }
}