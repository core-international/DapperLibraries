using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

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
    /// <param name="logger">The logger.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    void ArchiveOldTable(DapperContext dapperContext, string connectionStringName, string tableName, ILogger logger,
        ArchiveSetting archiveSetting, params string[] columnsToAdd);

    /// <summary>
    ///     Creates the archive table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    void CreateArchiveTableIfNotExists(DapperContext dapperContext, string connectionStringName, string tableName,
        ILogger logger, ArchiveSetting archiveSetting, params string[] columnsToAdd);
}