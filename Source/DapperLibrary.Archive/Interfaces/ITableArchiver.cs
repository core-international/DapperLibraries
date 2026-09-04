using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public interface ITableArchiver
{
    Task ArchiveOldTableAsync(ICustomConnection customConnection, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, int chunkSize, params string[] columnsToAdd);

    Task CreateArchiveTableIfNotExists(ICustomConnection customConnection, string tableName,
        ArchiveSetting archiveSetting, int primaryKeySize, params string[] columnsToAdd);
}