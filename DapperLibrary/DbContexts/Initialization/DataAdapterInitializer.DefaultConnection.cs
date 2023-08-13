using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.Initialization;

public partial class DataAdapterInitializer
{
    public Task<DbDataAdapter> InitializeDataAdapterAsync(IDapperContext dapperContext,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return InitializeDataAdapterWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, overwriteChanges, rowUpdatedHandler);
    }
}