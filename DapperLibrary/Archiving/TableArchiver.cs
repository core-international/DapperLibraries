#if NET35
#endif

using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Archiving;

/// <summary>
///     TableArchiver class.
/// </summary>
/// <seealso cref="DapperLibrary.Interfaces.ITableArchiver" />
public class TableArchiver : ITableArchiver
{
    /// <summary>
    ///     Archives the old table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    public async Task ArchiveOldTableAsync(DapperContext dapperContext, string connectionStringName, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize,
        ILogger? logger, IProgressNotifier? progressNotifier, params string[] columnsToAdd)
    {
        if (!archiveSetting.IsArchiveEnabled)
        {
            return;
        }

        if (tableName.StartsWith(archiveSetting.PrefixToArchive) ||
            tableName.StartsWith(archiveSetting.PrefixArchived))
        {
            return;
        }

        var loadTable =
            await dapperContext.LoadDataTableFromNameWithConnectionAsync(connectionStringName, tableName, true);
        await CreateArchiveTableIfNotExists(dapperContext, connectionStringName, tableName, archiveSetting,
            primaryKeySize,
            logger, columnsToAdd);
        loadTable.TableName = $"{archiveSetting.PrefixArchived}{loadTable.TableName}";
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable);
        EnrichPrimaryKeyWithModifiedDate(loadTable, columnsToAdd);
        await dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, loadTable,
            progressNotifier);
        await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, loadTable, logger, progressNotifier,
            false, ConflictOption.OverwriteChanges);
    }

    /// <summary>
    ///     Creates the archive table if not exists.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    public async Task CreateArchiveTableIfNotExists(DapperContext dapperContext, string connectionStringName,
        string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize,
        ILogger? logger, params string[] columnsToAdd)
    {
        if (tableName.StartsWith(archiveSetting.PrefixToArchive) ||
            tableName.StartsWith(archiveSetting.PrefixArchived))
        {
            return;
        }

        var loadTable =
            await dapperContext.LoadDataTableFromNameWithConnectionAsync(connectionStringName, tableName, false, "0=1");
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable);
        EnrichPrimaryKeyWithModifiedDate(loadTable, columnsToAdd);
        loadTable.TableName = $"{archiveSetting.PrefixArchived}{loadTable.TableName}";
        await dapperContext.CreateTableIfNotExistsWithConnectionAsync(connectionStringName, loadTable, primaryKeySize,
            logger);
    }

    /// <summary>
    ///     Enriches the primary key with modified date.
    /// </summary>
    /// <param name="loadTable">The load table.</param>
    /// <param name="columnsToAdd">The columns to add.</param>
    private static void EnrichPrimaryKeyWithModifiedDate(DataTable loadTable, params string[] columnsToAdd)
    {
        var list = loadTable.PrimaryKey.ToList();
        foreach (var columnToAdd in columnsToAdd)
        {
            list.Add(loadTable.Columns.Cast<DataColumn>()
                .FirstOrDefault(c => c.ColumnName == columnToAdd));
        }

        loadTable.PrimaryKey = list.ToArray();
    }
}