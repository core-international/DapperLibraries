using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive.Archiving;

public class TableArchiver : ITableArchiver
{
    public async Task ArchiveOldTableAsync(ICustomConnection customConnection,
        string tableName, ArchiveSetting archiveSetting, int primaryKeySize, int chunkSize,
        params string[] columnsToAdd)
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
            await customConnection.LoadDataTableFromNameAsync(tableName, true);
        await CreateArchiveTableIfNotExists(customConnection, tableName, archiveSetting,
            primaryKeySize, columnsToAdd);
        if (loadTable.Table != null)
        {
            loadTable.Table.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Table.TableName}";
            archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Table);
            EnrichPrimaryKeyWithModifiedDate(loadTable.Table, columnsToAdd);
            await customConnection.DeleteRowsByPrimaryKeysAsync(
                loadTable.Table, chunkSize);
            await customConnection.Context.ConnectionOperations.SaveDataTableAsync(customConnection.ConnectionStringName, 
                loadTable.Table, false, ConflictOption.OverwriteChanges);
        }
    }

    public async Task CreateArchiveTableIfNotExists(ICustomConnection customConnection,
        string tableName, ArchiveSetting archiveSetting, int primaryKeySize,
        params string[] columnsToAdd)
    {
        if (tableName.StartsWith(archiveSetting.PrefixToArchive) ||
            tableName.StartsWith(archiveSetting.PrefixArchived))
        {
            return;
        }

        var loadTable =
            await customConnection.LoadDataTableFromNameAsync(tableName, false, "0=1");
        archiveSetting.PrimaryKeysForTableType.SetPrimaryKeysForTableType(loadTable.Table);
        if (loadTable.Table != null)
        {
            EnrichPrimaryKeyWithModifiedDate(loadTable.Table, columnsToAdd);
            loadTable.Table.TableName = $"{archiveSetting.PrefixArchived}{loadTable.Table.TableName}";
            await customConnection.CreateTableIfNotExistsAsync(loadTable.Table,
                primaryKeySize);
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