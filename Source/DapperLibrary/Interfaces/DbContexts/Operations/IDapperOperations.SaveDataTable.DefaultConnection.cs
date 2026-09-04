using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    int SaveDataTable(DataTable? dataTable,
        bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
    int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, 
        bool emptyTable, bool addDateSuffix = false);
    Task<int> SaveDataTableAsync(DataTable? dataTable, 
        bool logSavedRows = false, ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
    Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        bool emptyTable, bool addDateSuffix = false);
}