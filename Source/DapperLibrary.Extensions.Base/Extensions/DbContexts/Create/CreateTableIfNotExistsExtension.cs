using DapperLibrary.Cache;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

public static partial class CreateTableIfNotExistsExtension
{
    extension(ICustomConnection customConnection)
    {
        public bool CreateTableIfNotExists(
            DataTable? dataTable, int primaryKeySize)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                CreateTableIfNotExistsAsync(customConnection, dataTable, 
                    primaryKeySize));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<bool> CreateTableIfNotExistsAsync(
            DataTable? dataTable, int primaryKeySize)
        {
            try
            {
                var dbConnection = ((DapperContext)customConnection.Context).CreateConnection(customConnection.ConnectionStringName);
                if (!await dbConnection.TableExistsAsync(dataTable?.TableName??string.Empty, ((DapperContext)customConnection.Context).Runner))
                {
                    var dbCommand = dbConnection.CreateCommand();
                    if (customConnection.Context.CommandTimeout != null)
                    {
                        dbCommand.CommandTimeout = customConnection.Context.CommandTimeout.Value;
                    }
                    dbCommand.Transaction = ((DapperContext)customConnection.Context).Transaction;
                    await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, customConnection.Context.DatabaseModel, 
                        customConnection.Context.PauseExecution, ((DapperContext)customConnection.Context).Runner, customConnection.Context.DatabaseModel.Logger);
                    var cacheKey = @$"select * from {customConnection.Context.DatabaseModel.EncloseInIdentifiers(dataTable?.TableName)} 
                                        where 0=1";
                    CacheUtility.Instance.RemoveValueFromCache(cacheKey);
                }

                if (((DapperContext)customConnection.Context).Behavior.CommandBehavior != CommandBehavior.CloseConnection && !((DapperContext)customConnection.Context).Behavior.KeepOpen)
                {
                    dbConnection.CloseConnection();
                }

                return true;
            }
            catch (Exception e)
            {
                var dapperContextException = new DapperContextException(e);
                if (customConnection.Context.ThrowExceptions)
                {
                    throw dapperContextException;
                }

                customConnection.Context.Exception = dapperContextException;

                return false;
            }
        }
    }
}