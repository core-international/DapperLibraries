using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NET35
using LoggerLibrary.Interfaces;
#else
using Microsoft.Extensions.Logging;
#endif

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class CreateTableExtension
    {
        /// <summary>
        /// Creates the data table if not exists.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="primaryKeySize">Size of the primary key.</param>
        /// <param name="logger">The logger.</param>
        public static void CreateDataTableIfNotExists(this DapperContext dapperContext,
            DataTable dataTable, int primaryKeySize, ILogger? logger)
        {
            dapperContext.CreateDataTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, logger);
        }

        /// <summary>
        /// Creates the or empty database table.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="tableArchiver">The table archiver.</param>
        /// <param name="archiveSetting">The archive setting.</param>
        /// <param name="primaryKeySize">Size of the primary key.</param>
        /// <param name="emptyTable">if set to <c>true</c> cleans the table.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="progressNotifier">The progress notifier.</param>
        public static void CreateOrEmptyDatabaseTable(this DapperContext dapperContext,
            DataTable dataTable, ITableArchiver? tableArchiver, ArchiveSetting archiveSetting, int primaryKeySize,
            bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null)
        {
            SetExtension.CreateOrEmptyDatabaseTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead, dataTable, tableArchiver, archiveSetting, primaryKeySize, emptyTable,
                logger, progressNotifier);
        }

        /// <summary>
        /// Creates the or empty original and save data table.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="table">The table.</param>
        /// <param name="conflictOption">The conflict option.</param>
        /// <param name="archiveSetting">The archive setting.</param>
        /// <param name="primaryKeySize">The primaryKeySize.</param>
        /// <param name="emptyTable">The emptyTable.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="progressNotifier">The progress notifier.</param>
        /// <param name="tableArchiver">The table archiver.</param>
        /// <param name="rowPreProcessor">The row pre processor.</param>
        /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
        /// <returns>System.Int32.</returns>
        public static int CreateOrEmptyOriginalAndSaveDataTable(this DapperContext dapperContext, DataTable table,
            ConflictOption conflictOption, ArchiveSetting archiveSetting, int primaryKeySize,
            bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
            ITableArchiver? tableArchiver = null, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            return dapperContext.CreateOrEmptyOriginalAndSaveDataTableWithConnection(dapperContext.ConnectionStringToRead, table,
                conflictOption,
                archiveSetting, primaryKeySize, emptyTable, logger, progressNotifier, tableArchiver, rowPreProcessor, addDateSuffix);
        }

        /// <summary>
        /// Creates the table if not exists.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The loaded table.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="primaryKeySize">The primaryKeySize.</param>
        /// <param name="logger">The logger.</param>
        /// <returns>IDbCommand.</returns>
        public static IDbCommand CreateTableIfNotExists(this DapperContext dapperContext,
            DataTable dataTable, string tableName,
            int primaryKeySize, ILogger? logger = null)
        {
            return dapperContext.CreateTableIfNotExistsWithConnection(dapperContext.ConnectionStringToRead, dataTable, tableName, primaryKeySize, logger);
        }


    }
}
