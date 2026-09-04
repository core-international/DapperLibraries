using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.Initialization;

internal partial class DataAdapterInitializer : IDataAdapterInitializer
{
    public Task<DbDataAdapter> InitializeDataAdapterAsync(IDapperContext dapperContext,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return InitializeDataAdapterAsync(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, overwriteChanges, rowUpdatedHandler);
    }
}