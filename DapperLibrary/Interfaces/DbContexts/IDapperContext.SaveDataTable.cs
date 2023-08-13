using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    int SaveDataTableWithConnection(DataTable? table, string connectionStringName, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false);
    int SaveDataTableWithConnection(string connectionStringName, DataTable? dataTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false);
    Task<int> SaveDataTableWithConnectionAsync(DataTable? table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false);
    Task<int> SaveDataTableWithConnectionAsync(string connectionStringName, DataTable? dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false);
    int SaveDataTable(DataTable? dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
    int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);
    Task<int> SaveDataTableAsync(string connectionStringName, DataTable? dataTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
    Task<int> SaveDataTableAsync(DataTable? dataTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
    Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);
}