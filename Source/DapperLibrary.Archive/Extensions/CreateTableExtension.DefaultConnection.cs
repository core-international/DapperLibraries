using System.Data;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateTableExtension
{
    extension(IDapperContext dapperContext)
    {
        public (int AffectedRows, string? SqlStatement) CreateOrEmptyOriginalAndSaveDataTable(DataTable table,
            ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, 
            ITableArchiver? tableArchiver, int chunkSize, IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyOriginalAndSaveDataTable(table,
                conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver,
                chunkSize, rowPreProcessor, addDateSuffix);
        }

        public string? CreateOrEmptyTable(DataTable? dataTable, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting, 
            ITableArchiver? tableArchiver, int chunkSize)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyTable(dataTable, primaryKeySize,
                emptyTable, archiveSetting, tableArchiver, chunkSize);
        }
    }
}