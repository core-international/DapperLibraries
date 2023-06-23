using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Archive.Archiving;

public class TableArchiver : ITableArchiver
{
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
        loadTable.Item1.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Item1.TableName}";
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Item1);
        EnrichPrimaryKeyWithModifiedDate(loadTable.Item1, columnsToAdd);
        await dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, loadTable.Item1,
            progressNotifier);
        await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, loadTable.Item1, logger, progressNotifier,
            false, ConflictOption.OverwriteChanges);
    }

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
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Item1);
        EnrichPrimaryKeyWithModifiedDate(loadTable.Item1, columnsToAdd);
        loadTable.Item1.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Item1.TableName}";
        await dapperContext.CreateTableIfNotExistsWithConnectionAsync(connectionStringName, loadTable.Item1, primaryKeySize,
            logger);
    }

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