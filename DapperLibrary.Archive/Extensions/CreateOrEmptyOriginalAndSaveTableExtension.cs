using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Statements;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class CreateOrEmptyOriginalAndSaveTableExtension
{
    public static (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName,
            conflictOption, primaryKeySize,
            emptyTable, "1=1", new object[0], archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix));
        
        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption, primaryKeySize,
            emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable table, ConflictOption conflictOption, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
    {
        return await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(table, connectionStringName, conflictOption, primaryKeySize, emptyTable, string.Empty, new object[0], archiveSetting,
            tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
    }

    public static async Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(this DapperContext dapperContext,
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
        if (dataTable != null)
        {
            dataTable.PrimaryKey =
                dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
            dataTable.LoadTableAsInsert(table.ToDataReader());

            var sql = await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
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

            return (saveDataTable, sql);
        }

        return (0, string.Empty);
    }

}