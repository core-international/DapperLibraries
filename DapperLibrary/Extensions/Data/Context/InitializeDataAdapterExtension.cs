using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Internals;

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class InitializeDataAdapterExtension
    {
        /// <summary>
        ///     Initializes the data adapter.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="overwriteChanges">The overwrite changes.</param>
        /// <param name="rowUpdatedHandler">The row updated handler.</param>
        /// <returns></returns>
        public static DbDataAdapter InitializeDataAdapterWithConnection(DapperContext dapperContext,
            string connectionStringName,
            DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
            EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            DbConnectionUtility.OpenConnectionAsync(dbConnection).Wait();
            var dbCommand = dbConnection.CreateCommand();
            var dbDataAdapter = dapperContext.Factory.CreateDataAdapter();
            if (rowUpdatedHandler != null)
            {
                dapperContext.Factory.RowUpdated += new RowUpdatedContainer(rowUpdatedHandler).Factory_RowUpdated;
            }

            dbDataAdapter!.SelectCommand = dbCommand;
            dbCommand.CommandText = dataTable.ToSelect();
            var dbCommandBuilder = dapperContext.Factory.CreateCommandBuilder();
            dbCommandBuilder!.ConflictOption = overwriteChanges;
            dbCommandBuilder.DataAdapter = dbDataAdapter;
            var builder = dbCommandBuilder;
            dbDataAdapter.InsertCommand = builder.GetInsertCommand();
            if (dataTable.PrimaryKey.Length > 0)
            {
                dbDataAdapter.UpdateCommand = builder.GetUpdateCommand();
                dbDataAdapter.DeleteCommand = builder.GetDeleteCommand();
            }

            return dbDataAdapter;
        }
    }
}