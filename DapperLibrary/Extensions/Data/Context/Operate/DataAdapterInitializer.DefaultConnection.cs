using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context.Operate
{
    public static partial class DataAdapterInitializer
    {
        /// <summary>
        /// Initializes the data adapter.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="overwriteChanges">The overwrite changes.</param>
        /// <param name="rowUpdatedHandler">The row updated handler.</param>
        /// <returns>DbDataAdapter.</returns>
        public static DbDataAdapter InitializeDataAdapterWithConnection(this DapperContext dapperContext,
            DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
            EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
        {
            return dapperContext.InitializeDataAdapterWithConnection(dapperContext.ConnectionStringToRead, dataTable, overwriteChanges, rowUpdatedHandler);
        }
    }
}
