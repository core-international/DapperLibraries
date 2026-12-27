using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableFromSelectExtension
{
    extension(ICustomConnection customConnection)
    {
        public DataTable? LoadDataTableFromSelect(string? select, 
            params object?[] values)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                customConnection.LoadDataTableFromSelectAsync(select, values));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<DataTable?> LoadDataTableFromSelectAsync(
            string? select, params object?[] values)
        {
            using var dataReader = await ((DapperContext)customConnection.Context).ConnectionOperations.GetDataReaderAsync(
                customConnection.ConnectionStringName, select, values);
            var table = new DataTable();
            if (dataReader != null)
            {
                table.Load(dataReader);
            }

            return table;
        }
    }
}