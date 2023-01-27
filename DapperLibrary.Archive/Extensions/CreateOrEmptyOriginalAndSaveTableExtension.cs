using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Interfaces;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateOrEmptyOriginalAndSaveTableExtension
{
    public static int CreateOrEmptyOriginalAndSaveTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.Run(()=>context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName,
            conflictOption, primaryKeySize,
            emptyTable, "1=1", new object[0], archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix)).Result;
    }

    public static int CreateOrEmptyOriginalAndSaveTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return context.Run(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption, primaryKeySize,
            emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix)).Result;
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="table">The table.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> add date suffix.</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable table, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption, primaryKeySize, emptyTable, string.Empty, new object[0], archiveSetting, 
            tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    /// <summary>
    ///     Creates the or empty original and save data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="conflictOption">The conflict option.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        DataTable table, string connectionStringName, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, IRowPreProcessor? rowPreProcessor = null,
        bool addDateSuffix = false)
    {
        if (addDateSuffix)
        {
            table.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
        }

        var dataTable = table.CloneWithName();
        var list = table.PrimaryKey.Select(p => p.ColumnName).ToList();
        dataTable.PrimaryKey = dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
        dataTable.LoadTableAsInsert(table.ToDataReader());

        await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier);
        if (rowPreProcessor != null)
        {
            if (logger != null)
            {
                logger.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");
            }

            await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, dapperContext, connectionStringName, logger,
                progressNotifier);
        }

        var saveDataTable = await SaveChangesInDataTable.SaveChangesInDataTableAsync(dapperContext,
            connectionStringName, conflictOption, logger, progressNotifier, dataTable);

        return saveDataTable;
    }

}