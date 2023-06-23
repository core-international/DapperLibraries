using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateOrEmptyTableExtension
{
    public static string CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return context.CreateOrEmptyTableWithConnection(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NETFRAMEWORK
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static string CreateOrEmptyTableWithConnection(this DapperContext context, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        return context.RunAsync(() => context.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier)).WaitForTask();
    }

    public static async Task<string> CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return await dapperContext.CreateOrEmptyTableWithConnectionAsync(connectionStringName, dataTable,
            primaryKeySize, emptyTable, string.Empty,
#if NET35 || NET40 || NET45
            new object[0],
#else
            System.Array.Empty<object>(),
#endif
            archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static async Task<string> CreateOrEmptyTableWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, int primaryKeySize, bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        var dbCommand = dbConnection.CreateCommand();
        if (!await ExistsUtility.TableExistsAsync( dbConnection,dataTable.TableName))
        {
            return await ExistsUtility.CreateDataTableAsync(dbCommand, dataTable, primaryKeySize, dapperContext.DatabaseModel, logger, dapperContext.PauseExecution);
        }
        else if (emptyTable)
        {
            if (tableArchiver != null)
            {
                await tableArchiver.ArchiveOldTableAsync(dapperContext, connectionStringName, dataTable.TableName,
                    archiveSetting, primaryKeySize, logger, progressNotifier);
            }

            return await ExistsUtility.EmptyDataTableAsync(dbCommand, dapperContext.DatabaseModel, dapperContext.ParameterModel, dataTable.TableName, where, values, dapperContext.PauseExecution);
        }

        return string.Empty;
    }
}