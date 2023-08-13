using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SaveDataSet(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return SaveDataSetWithConnection(dataSet, ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }

    public virtual Task<int> SaveDataSetAsync(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return SaveDataSetWithConnectionAsync(dataSet, ConnectionStringToRead, rowPreProcessor, primaryKeySize,
            emptyTable, logger, progressNotifier, addDateSuffix);
    }
}