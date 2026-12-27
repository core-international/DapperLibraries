using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public static partial class SaveDataSetExtension
{
    extension(ICustomConnection customConnection)
    {
        public (int, string?[]) SaveDataSet(DataSet dataSet, 
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, bool emptyTable, int chunkSize, bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = ((DapperContext)customConnection.Context).Runner.ExecuteAsync(() => customConnection.SaveDataSetAsync(
                dataSet, rowPreProcessor, primaryKeySize, archiveSetting, tableArchiver, emptyTable,
                chunkSize, addDateSuffix));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<(int, string?[])> SaveDataSetAsync(DataSet dataSet,
             IRowPreProcessor? rowPreProcessor, int primaryKeySize,
            ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, bool emptyTable, int chunkSize, bool addDateSuffix = false)
        {
            var n = 0;
            var list = new List<string?>();
            for (var i = 0; i < dataSet.Tables.Count; i++)
            {
                var saveDataTable = await customConnection.SaveDataTableAsync(dataSet.Tables[i],
                    rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize,
                    addDateSuffix);
                n += saveDataTable.AffectedRows;
                list.Add(saveDataTable.SqlStatement);
                if (saveDataTable.AffectedRows < 0)
                {
                    return (-1, list.ToArray());
                }
            }

            return (n, list.ToArray());
        }
    }
}