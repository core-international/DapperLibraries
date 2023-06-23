using System;
using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetTableColumnsFromDbExtension
{
    public static DataColumnCollection? GetTableColumnsFromDbWithConnection(this DapperContext context,
        string connectionStringName, DataTable dataTable)
    {
        return context.RunAsync(() => context.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable)).WaitForTask();
    }

    public static async Task<DataColumnCollection?> GetTableColumnsFromDbWithConnectionAsync(
        this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandText = dataTable.ToSelect(dapperContext.DatabaseModel);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            if (dapperContext.DumpCommand)
            {
                dapperContext.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }
            if (!dapperContext.PauseExecution)
            {
                using var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
                var table = dataReader.ToDataTable();
                return table.Columns;
            }

            return null;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

            return null;
        }
    }
}