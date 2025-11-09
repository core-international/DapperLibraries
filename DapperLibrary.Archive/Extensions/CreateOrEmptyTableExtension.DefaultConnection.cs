using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateOrEmptyTableExtension
{
    extension(IDapperContext dapperContext)
    {
        public string? CreateOrEmptyTable(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize,
            IProgressNotifier? progressNotifier = null)
        {
            return CreateOrEmptyTable(dapperContext[dapperContext.ConnectionStringToRead], dataTable, primaryKeySize, 
                emptyTable, where, values, archiveSetting, tableArchiver,chunkSize, progressNotifier);
        }

        public Task<string> CreateOrEmptyTableAsync(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, int chunkSize,
            ITableArchiver? tableArchiver)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyTableAsync(
                dataTable, 
                primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver,chunkSize);
        }
    }
}