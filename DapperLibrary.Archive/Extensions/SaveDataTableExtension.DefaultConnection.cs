using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive;

public static partial
    class SaveDataTableExtension
{
    public static (int AffectedRows, string? SqlStatement) SaveDataTable(this DapperContext dapperContext, DataTable table, IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnection(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }

    public static Task<(int AffectedRows, string? SqlStatement)> SaveDataTableAsync(this DapperContext dapperContext, DataTable table,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, ILogger? logger = null, IProgressNotifier? progressNotifier = null, bool addDateSuffix = false)
    {
        return dapperContext.SaveDataTableWithConnectionAsync(table, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
            logger, progressNotifier, addDateSuffix);
    }
}