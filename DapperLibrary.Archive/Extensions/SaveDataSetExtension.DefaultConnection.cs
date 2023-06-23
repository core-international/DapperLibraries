using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class SaveDataSetExtension
{
    public static (int, string[]) SaveDataSet(this DapperContext dapperContext, DataSet dataSet, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnection(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, archiveSetting, tableArchiver, emptyTable, logger, progressNotifier, addDateSuffix);
    }

    public static Task<(int, string[])> SaveDataSetAsync(this DapperContext dapperContext, DataSet dataSet,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnectionAsync(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, archiveSetting, tableArchiver, emptyTable, logger, progressNotifier, addDateSuffix);
    }
}