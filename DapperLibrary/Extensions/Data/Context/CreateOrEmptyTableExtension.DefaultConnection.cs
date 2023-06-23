using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class CreateOrEmptyTableExtension
{
    public static bool CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return CreateOrEmptyTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, logger, progressNotifier);
    }

    public static bool CreateOrEmptyTable(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnection(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, logger, progressNotifier);
    }

    public static Task CreateOrEmptyTableAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return CreateOrEmptyTableWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
            dataTable, primaryKeySize, emptyTable, logger, progressNotifier);
    }

    public static Task<bool> CreateOrEmptyTableAsync(this DapperContext dapperContext,
        DataTable dataTable, int primaryKeySize,
        bool emptyTable, string where, object[] values, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.CreateOrEmptyTableWithConnectionAsync(dapperContext.ConnectionStringToRead, dataTable, primaryKeySize, emptyTable, where, values, logger);
    }
}