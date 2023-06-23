using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataSetExtension
{
    public static int SaveDataSetWithConnection(this DapperContext context, DataSet dataSet,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return context.RunAsync(() => context.SaveDataSetWithConnectionAsync(dataSet, connectionStringName,
            rowPreProcessor,
            primaryKeySize, emptyTable, logger, progressNotifier, addDateSuffix)).WaitForTask();
    }

    public static async Task<int> SaveDataSetWithConnectionAsync(this DapperContext dapperContext, DataSet dataSet,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(dataSet.Tables[i],
                connectionStringName,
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