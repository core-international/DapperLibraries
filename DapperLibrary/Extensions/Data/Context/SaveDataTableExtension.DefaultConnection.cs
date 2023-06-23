using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Extensions.Data.Context;

public static partial
    class SaveDataTableExtension
{
    public static int SaveDataTable(this DapperContext dapperContext, DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    public static int SaveDataTable(this DapperContext dapperContext, DataTable table,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier,
            addDateSuffix);
    }

    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, 
        DataTable dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, logger,
            progressNotifier, logSavedRows, conflictOption,
            rowUpdatedHandler);
    }

    public static Task<int> SaveDataTableAsync(this DapperContext dapperContext, DataTable table,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier,
            addDateSuffix);
    }
}