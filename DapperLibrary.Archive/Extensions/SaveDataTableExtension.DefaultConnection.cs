using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public static partial
    class SaveDataTableExtension
{
    extension(IDapperContext dapperContext)
    {
        public (int AffectedRows, string? SqlStatement) SaveDataTable(DataTable table, IRowPreProcessor? rowPreProcessor,
            int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize,
            bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].SaveDataTable(table, rowPreProcessor, 
                primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize, addDateSuffix);
        }

        public Task<(int AffectedRows, string? SqlStatement)> SaveDataTableAsync(DataTable table,
            IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].SaveDataTableAsync(table, rowPreProcessor, 
                primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize, addDateSuffix);
        }
    }
}