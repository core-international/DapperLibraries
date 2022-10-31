using System;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.DbContexts.Initialization
{
    public partial class DataAdapterInitializer
    {
        /// <summary>
        ///     Initializes the data adapter.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="overwriteChanges">The overwrite changes.</param>
        /// <param name="rowUpdatedHandler">The row updated handler.</param>
        /// <returns></returns>
        public DbDataAdapter InitializeDataAdapter(DapperContext dapperContext,
            DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
            EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
        {
            return InitializeDataAdapterWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
                dataTable, overwriteChanges, rowUpdatedHandler);
        }
    }
}