using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40 || NET5_0 || NET6_0
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Interfaces;

/// <summary>
///     ITableArchiver interface.
/// </summary>
public interface ITableArchiver
{
    /// <summary>
    ///     Archives the old table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize"></param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    Task ArchiveOldTableAsync(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, IProgressNotifier? progressNotifier,
        params string[] columnsToAdd);

    /// <summary>
    ///     Creates the archive table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize"></param>
    /// <param name="logger">The logger.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    Task CreateArchiveTableIfNotExists(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, ILogger? logger, params string[] columnsToAdd);
}