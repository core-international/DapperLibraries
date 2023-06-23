using System.Threading.Tasks;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive.Interfaces;

public interface ITableArchiver
{
    Task ArchiveOldTableAsync(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, IProgressNotifier? progressNotifier,
        params string[] columnsToAdd);

    Task CreateArchiveTableIfNotExists(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, params string[] columnsToAdd);
}