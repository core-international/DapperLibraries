using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    int SaveDataSetWithConnection(DataSet dataSet, string connectionStringName, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);
    Task<int> SaveDataSetWithConnectionAsync(DataSet dataSet, string connectionStringName, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);
    int SaveDataSet(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);

    Task<int> SaveDataSetAsync(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false);
}