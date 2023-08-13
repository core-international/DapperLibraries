using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive;

public static partial class SaveDataSetExtension
{
    public static (int, string?[]) SaveDataSetWithConnection(this DapperContext context, DataSet dataSet,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.SaveDataSetWithConnectionAsync(dataSet, connectionStringName, rowPreProcessor,
            primaryKeySize, archiveSetting, tableArchiver, emptyTable, logger, progressNotifier, addDateSuffix));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<(int, string?[])> SaveDataSetWithConnectionAsync(this DapperContext dapperContext, DataSet dataSet,
        string connectionStringName, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        var n = 0;
        var list = new List<string?>();
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(dataSet.Tables[i],
                connectionStringName,
                rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, addDateSuffix);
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