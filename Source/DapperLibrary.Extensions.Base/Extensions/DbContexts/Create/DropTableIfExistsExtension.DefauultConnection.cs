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
    extension(IDapperContext dapperContext)
    {
        public string? DropTableIfExists(DataTable? dataTable)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)dapperContext).Runner.ExecuteAsync(async () =>
                await dapperContext.DropTableIfExistsAsync(dataTable));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public string? DropTableIfExists(string tableName)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)dapperContext).Runner.ExecuteAsync(() =>
                dapperContext[dapperContext.ConnectionStringToRead].DropTableIfExistsAsync(tableName));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<string?> DropTableIfExistsAsync(string tableName)
        {
            return await dapperContext[dapperContext.ConnectionStringToRead].DropTableIfExistsAsync(tableName);
        }

        public async Task<string?> DropTableIfExistsAsync(DataTable? dataTable)
        {
            var tableName = dataTable?.TableName ?? string.Empty;
            return await dapperContext[dapperContext.ConnectionStringToRead].DropTableIfExistsAsync(tableName);
        }
    }
}