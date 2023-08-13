using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class SaveDataTableExtension
{
    public static (int AffectedRows, string? SqlStatement) SaveDataTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.SaveDataTableWithConnectionAsync(table, connectionStringName,
            rowPreProcessor,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<(int AffectedRows, string? SqlStatement)> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        (int AffectedRows, string? SqlStatement) saved= default;
        try
        {
            logger?.LogInformation($"Saving worksheet: '{table.TableName}' ");
            saved = await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName,
                table, ConflictOption.OverwriteChanges, primaryKeySize,
                emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
            if (saved.AffectedRows >= 0)
            {
                n += saved.AffectedRows;
            }
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(e, e.Message);
                return (-1, saved.SqlStatement);
            }

            throw;
        }

        return (n, saved.SqlStatement);
    }
}