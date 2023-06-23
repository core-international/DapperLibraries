using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class CreateOrEmptyTableExtension
{
    public static string CreateOrEmptyTable(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return CreateOrEmptyTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static string CreateOrEmptyTable(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static Task<string> CreateOrEmptyTableAsync(this DapperContext dapperContext, DataTable dataTable, int primaryKeySize,
        bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return CreateOrEmptyTableWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier);
    }

    public static Task<string> CreateOrEmptyTableAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, logger, progressNotifier);
    }
}