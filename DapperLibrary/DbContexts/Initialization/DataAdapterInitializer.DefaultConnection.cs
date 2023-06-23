using System;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.DbContexts.Initialization;

public partial class DataAdapterInitializer
{
    public DbDataAdapter InitializeDataAdapter(DapperContext dapperContext,
        DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return InitializeDataAdapterWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, overwriteChanges, rowUpdatedHandler);
    }
}