using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive.Extensions;

public static partial
    class SaveDataTableExtension
{
    public static (int, string) SaveDataTable(this DapperContext dapperContext, DataTable table, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }

    public static Task<(int, string)> SaveDataTableAsync(this DapperContext dapperContext, DataTable table,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }
}