using DapperLibrary.Cache;
using DapperLibrary.DbContexts.Model;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class DropTableIfExistsExtension
{
    extension(ICustomConnection customConnection)
    {
        public string? DropTableIfExists(DataTable? dataTable)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.DropTableIfExistsAsync(dataTable));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public string? DropTableIfExists(string tableName)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() =>
                customConnection.DropTableIfExistsAsync(tableName));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<string?> DropTableIfExistsAsync(DataTable? dataTable)
        {
            return await DropTableIfExistsAsync(customConnection,
                dataTable?.TableName ?? string.Empty);
        }
    }

    public static async Task<string> DropTableIfExistsAsync(this ICustomConnection customConnection,
        string tableName)
    {
        try
        {
            var connection = customConnection.Context.CreateConnection(customConnection.ConnectionStringName);
            if (await connection.TableExistsAsync(tableName, customConnection.Context.Runner))
            {
                var commandText = $"drop table {customConnection.Context.DatabaseModel.EncloseInIdentifiers(tableName)}";
                await customConnection.Context.Operations.SetDataAsync(commandText);
                if (tableName != null)
                {
                    CacheUtility.Instance.RemoveValueFromCacheContaining(tableName,
#pragma warning disable CS8604 // Possible null reference argument.
                            customConnection.Context.ConnectionStrings.Current.ConnectionString);
#pragma warning restore CS8604 // Possible null reference argument.
                    CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{tableName}");
                }

                CacheUtility.Instance.RemoveValueFromCache("Tables");
                CacheUtility.RemoveSchemaListingsFromCache();
                return commandText;
            }

            return string.Empty;
        }
        catch (Exception e)
        {
            customConnection.Context.DatabaseModel.Logger?.LogError(
#if NET35
                e,
#else
                0,
#endif
                e.Message);
            var dapperContextException = new DapperContextException(e);
            if (customConnection.Context.ThrowExceptions)
            {
                throw dapperContextException;
            }

            customConnection.Context.Exception = dapperContextException;

            return string.Empty;
        }
    }
}