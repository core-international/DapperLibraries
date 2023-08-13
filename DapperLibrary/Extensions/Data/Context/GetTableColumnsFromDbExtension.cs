using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;

namespace DapperLibrary.Data.Context;

public static partial class GetTableColumnsFromDbExtension
{
    public static DataColumnCollection? GetTableColumnsFromDbWithConnection(this IDapperContext context,
        string connectionStringName, DataTable? dataTable)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DataColumnCollection?> GetTableColumnsFromDbWithConnectionAsync(
        this IDapperContext context,
        string connectionStringName, DataTable? dataTable)
    {
        try
        {
            var dbConnection = context.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = context.Transaction;
            dbCommand.CommandText = dataTable.ToSelect(context.DatabaseModel);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
            if (context.DumpCommand)
            {
                context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
            }
            if (!context.PauseExecution)
            {
                using var dataReader = await dbCommand.ExecuteReaderAsync(context.CommandBehavior
#if NET35 || NET40
                    , context.Runner
#endif
                );
                var table = dataReader.ToDataTable();
                return table.Columns;
            }

            return null;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            context.Exception = dapperContextException;

            return null;
        }
    }
}