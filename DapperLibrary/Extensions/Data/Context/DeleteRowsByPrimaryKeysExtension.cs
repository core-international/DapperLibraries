using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using DapperLibrary.Statements;

namespace DapperLibrary.Data.Context;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    public static int DeleteRowsByPrimaryKeysWithConnection(this IDapperContext context,
        string connectionStringName, DataTable? dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, dataTable, progressNotifier));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int> DeleteRowsByPrimaryKeysWithConnectionAsync(this IDapperContext context,
        string connectionStringName, DataTable? dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        try
        {
            var n = 0;
            var dbConnection = context.CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.Transaction = context.Transaction;
            var where = string.Empty;
            var i = 0;
            var values = new List<object>();
            var dataRowCollection = dataTable?.Rows.Cast<DataRow>().ToArray()??[];
            for (var index = 0; index < dataRowCollection.Length; index++)
            {
                progressNotifier?.SetProgress(index + 1, dataRowCollection.Length);
                var loadedEntityTableRow = dataRowCollection[index];
                var join = string.Join(" AND ", dataTable?.PrimaryKey.Select(pk =>
                {
                    var argColumnName = pk.ColumnName;
                    var value = loadedEntityTableRow[pk];
                    values.Add(value);

                    var s = $"{context.EncloseInIdentifiers(argColumnName)}={{{i}}}";
                    i++;
                    return s;
                }).ToArray() ?? []);
                where += string.IsNullOrEmpty(where) ? join : $" OR\n {join}";
                if ((index % SaveDataTableInChunksExtension.ChunkSize != 0 || index == 0) &&
                    index != (dataTable?.Rows.Count??0) - 1)
                {
                    continue;
                }

                dbCommand.Parameters.Clear();
                if (string.IsNullOrEmpty(where))
                {
                    where = "0=1";
                }

                dbCommand.CommandText = $"DELETE FROM {context.EncloseInIdentifiers(dataTable?.TableName)} WHERE\n {where}";
                dbCommand.PrepareCommandParameters(context.DatabaseModel, context.ParameterModel, dbCommand.CommandText, values.ToArray());
                if (context.DumpCommand)
                {
                    context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }
                n += context.PauseExecution ? 0 : await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                    context.Runner
#endif
                )
#if NET35 || NET40
                ?? 0
#endif
                ;
                context.SetOutputParameterValues(values, dbCommand);
                where = string.Empty;
                i = 0;
                values.Clear();
                progressNotifier?.SetProgress(index, dataTable?.Rows.Count??0);
            }

            if (((IDapperContextInternal)context).CommandBehaviorHelper!.CommandBehavior != CommandBehavior.CloseConnection)
            {
                if (((IDapperContextInternal)context).CommandBehaviorHelper!.CommandBehavior != CommandBehavior.CloseConnection)
                {
                    dbConnection.CloseConnection();
                }
            }

            return n;

        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            context.Exception = dapperContextException;

            return -1;
        }
    }
}