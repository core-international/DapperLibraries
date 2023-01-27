using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

/// <summary>
///     SaveExtension class
/// </summary>
public static partial class SaveDataTableExtension
{
    /// <summary>
    ///     Saves the data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int SaveDataTableWithConnection(this DapperContext context, DataTable table,
        string connectionStringName, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return context.Run(() => context.SaveDataTableWithConnectionAsync(table, connectionStringName,
            rowPreProcessor,
            primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, addDateSuffix)).Result;
    }

    /// <summary>
    ///     Saves the data table asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="table">The table.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static async Task<int> SaveDataTableWithConnectionAsync(this DapperContext dapperContext, DataTable table, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        try
        {
            logger?.LogInformation($"Saving worksheet: '{table.TableName}' ");
            var saved = await dapperContext.CreateOrEmptyOriginalAndSaveTableWithConnectionAsync(connectionStringName,
                table, ConflictOption.OverwriteChanges, primaryKeySize,
                emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, rowPreProcessor, addDateSuffix);
            if (saved >= 0)
            {
                n += saved;
            }
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(0, e, e.Message);
                return -1;
            }

            throw;
        }

        return n;
    }
}