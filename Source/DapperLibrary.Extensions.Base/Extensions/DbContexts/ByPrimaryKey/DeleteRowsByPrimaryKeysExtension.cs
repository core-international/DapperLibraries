using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    public static int DeleteRowsByPrimaryKeys(this ICustomConnection customConnection, 
        DataTable? dataTable, int chunkSize = 100)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
            customConnection.DeleteRowsByPrimaryKeysAsync(dataTable, chunkSize));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<int> DeleteRowsByPrimaryKeysAsync(this ICustomConnection customConnection,
        DataTable? dataTable, int chunkSize = 100)
    {
        try
        {
            var n = 0;
            var dbConnection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
            await dbConnection.OpenConnectionAsync(customConnection.Context.Runner);
            var dbCommand = dbConnection.CreateCommand();
            if (customConnection.Context.CommandTimeout != null)
            {
                dbCommand.CommandTimeout = customConnection.Context.CommandTimeout.Value;
            }

            dbCommand.Transaction = customConnection.Context.Transaction;
            var where = string.Empty;
            var i = 0;
            var values = new List<object>();
            var dataRowCollection = dataTable?.Rows.Cast<DataRow>().ToArray() ?? [];
            for (var index = 0; index < dataRowCollection.Length; index++)
            {
                customConnection.Context.DatabaseModel.ProgressNotifier?.SetProgress(index + 1, dataRowCollection.Length);
                var loadedEntityTableRow = dataRowCollection[index];
                var join = string.Join(" AND ", dataTable?.PrimaryKey.Select(pk =>
                {
                    var argColumnName = pk.ColumnName;
                    var value = loadedEntityTableRow[pk];
                    values.Add(value);

                    var s = $"{customConnection.Context.DatabaseModel.EncloseInIdentifiers(argColumnName)}={{{i}}}";
                    i++;
                    return s;
                }).ToArray() ?? []);
                where += string.IsNullOrEmpty(where) ? join : $" OR\n {join}";
                if ((index % chunkSize != 0 || index == 0) &&
                    index != (dataTable?.Rows.Count ?? 0) - 1)
                {
                    continue;
                }

                dbCommand.Parameters.Clear();
                if (string.IsNullOrEmpty(where))
                {
                    where = "0=1";
                }

                dbCommand.CommandText =
                    $"DELETE FROM {customConnection.Context.DatabaseModel.EncloseInIdentifiers(dataTable?.TableName)} WHERE\n {where}";
                dbCommand.PrepareCommandParameters(customConnection.Context.DatabaseModel, customConnection.Context.ParameterModel,
                    dbCommand.CommandText, values.ToArray());
                if (customConnection.Context.DatabaseModel.DumpCommand)
                {
                    customConnection.Context.DatabaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
                }

                n += customConnection.Context.PauseExecution
                        ? 0
                        : await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                            ((DapperContext)customConnection.Context).Runner
#endif
                        )
#if NET35 || NET40
                ?? 0
#endif
                    ;
                customConnection.Context.SetOutputParameterValues(values, dbCommand);
                where = string.Empty;
                i = 0;
                values.Clear();
                customConnection.Context.DatabaseModel.ProgressNotifier?.SetProgress(index, dataTable?.Rows.Count ?? 0);
            }

            if (customConnection.Context.Behavior.CommandBehavior != CommandBehavior.CloseConnection &&
                !customConnection.Context.Behavior.KeepOpen)
            {
                dbConnection.CloseConnection();
            }

            return n;
        }
        catch (Exception e)
        {
            var dapperContextException = new DapperContextException(e);
            if (customConnection.Context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            customConnection.Context.Exception = dapperContextException;

            return -1;
        }
    }
}