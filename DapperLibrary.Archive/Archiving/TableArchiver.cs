using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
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
        if (loadTable.Table != null)
        {
            loadTable.Table.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Table.TableName}";
            archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Table);
            EnrichPrimaryKeyWithModifiedDate(loadTable.Table, columnsToAdd);
            await dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, loadTable.Table,
                progressNotifier);
            await dapperContext.SaveDataTableWithConnectionAsync(connectionStringName, loadTable.Table, logger,
                progressNotifier,
                false, ConflictOption.OverwriteChanges);
        }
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
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Table);
        if (loadTable.Table != null)
        {
            EnrichPrimaryKeyWithModifiedDate(loadTable.Table, columnsToAdd);
            loadTable.Table.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Table.TableName}";
            await dapperContext.CreateTableIfNotExistsWithConnectionAsync(connectionStringName, loadTable.Table,
                primaryKeySize,
                logger);
        }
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