using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts;

public static class DapperContextSaveDataSetExtension
{
    extension(ICustomConnection customConnection)
    {
        public int SaveDataSet(DataSet dataSet, 
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
            bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => 
                customConnection.SaveDataSetAsync(dataSet, 
                rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix: addDateSuffix));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<int> SaveDataSetAsync(DataSet dataSet, 
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
            bool addDateSuffix = false)
        {
            var n = 0;
            for (var i = 0; i < dataSet.Tables.Count; i++)
            {
                var saveDataTable = await ((DapperContext)customConnection.Context).ConnectionOperations.SaveDataTableAsync(customConnection.ConnectionStringName, dataSet.Tables[i], rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
                n += saveDataTable;
                if (saveDataTable < 0)
                {
                    return -1;
                }
            }

            return n;
        }
    }
}