using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.Initialization;

internal interface IDataAdapterInitializer
{
    Task<DbDataAdapter> InitializeDataAdapterAsync(IDapperContext dapperContext,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);

    event EventHandler<DbCommandEventArgs>? GetDeleteCommand;

    event EventHandler<DbCommandEventArgs>? GetInsertCommand;
    
    event EventHandler<DbCommandEventArgs>? GetUpdateCommand;

    Task<DbDataAdapter> InitializeDataAdapterAsync(IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null);
}