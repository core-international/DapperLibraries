using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataSetExtension
{
    public static int SaveDataSet(this DapperContext dapperContext, DataSet dataSet,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnection(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }

    public static Task<int> SaveDataSetAsync(this DapperContext dapperContext, DataSet dataSet,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnectionAsync(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }
}