using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int SaveDataTable(string connectionStringName, DataTable? dataTable,
        bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null, bool useTransaction = false);
    Task<int> SaveDataTableAsync(string connectionStringName,
        DataTable? table,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, bool addDateSuffix = false);
    Task<int> SaveDataTableAsync(string connectionStringName, DataTable? dataTable,
        bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
}