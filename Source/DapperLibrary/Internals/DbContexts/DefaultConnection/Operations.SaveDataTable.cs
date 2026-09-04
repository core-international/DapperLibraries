using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public virtual int SaveDataTable(DataTable? dataTable,
        bool logSavedRows = false, ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.ConnectionOperations.SaveDataTable(dapperContext.ConnectionStringToRead, dataTable, logSavedRows,
            conflictOption, rowUpdatedHandler);
    }

    public virtual int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, bool addDateSuffix = false)
    {
        return dapperContext.ConnectionOperations.SaveDataTable(dapperContext.ConnectionStringToRead, table, rowPreProcessor,
            primaryKeySize, emptyTable, addDateSuffix);
    }

    public virtual Task<int> SaveDataTableAsync(DataTable? dataTable,
        bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return dapperContext.ConnectionOperations.SaveDataTableAsync(dapperContext.ConnectionStringToRead, dataTable,
            logSavedRows, conflictOption, rowUpdatedHandler);
    }
}