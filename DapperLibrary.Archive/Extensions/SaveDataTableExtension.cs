using System;
using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class SaveDataTableExtension
{
    public static (int, string) SaveDataTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return context.RunAsync(() => context.SaveDataTableWithConnectionAsync(table, connectionStringName,
            rowPreProcessor,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, addDateSuffix)).WaitForTask();
    }

    public static async Task<(int, string)> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        (int, string) saved= default;
        try
        {
            logger?.LogInformation($"Saving worksheet: '{table.TableName}' ");
            saved = await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName,
                table, ConflictOption.OverwriteChanges, primaryKeySize,
                emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
            if (saved.Item1 >= 0)
            {
                n += saved.Item1;
            }
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(e, e.Message);
                return (-1, saved.Item2);
            }

            throw;
        }

        return (n, saved.Item2);
    }
}