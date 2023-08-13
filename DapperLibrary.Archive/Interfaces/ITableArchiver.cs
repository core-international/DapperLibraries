using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive;

public interface ITableArchiver
{
    Task ArchiveOldTableAsync(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, IProgressNotifier? progressNotifier,
        params string[] columnsToAdd);

    Task CreateArchiveTableIfNotExists(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, params string[] columnsToAdd);
}