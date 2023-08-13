using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SaveDataSetWithConnection(DataSet dataSet, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var runAsync = Runner.ExecuteAsync(() => SaveDataSetWithConnectionAsync(dataSet, connectionStringName,
            rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual async Task<int> SaveDataSetWithConnectionAsync(DataSet dataSet, string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ILogger? logger = null,
        IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = await SaveDataTableWithConnectionAsync(dataSet.Tables[i], connectionStringName,
                rowPreProcessor, primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix);
            n += saveDataTable;
            if (saveDataTable < 0)
            {
                return -1;
            }
        }

        return n;
    }
}