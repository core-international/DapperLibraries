using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateOrEmptyOriginalAndSaveTableExtension
{
    extension(IDapperContext dapperContext)
    {
        public (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveTable(DataTable table,
            ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values,
            ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize, ILogger? logger,
            IRowPreProcessor? rowPreProcessor = null,
            bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyOriginalAndSaveTable(table,
                conflictOption, primaryKeySize, emptyTable, where, values,
                archiveSetting, tableArchiver,
                chunkSize, rowPreProcessor, addDateSuffix);
        }

        public Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableAsync(DataTable table,
            ConflictOption conflictOption, int primaryKeySize, bool emptyTable, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyOriginalAndSaveTableAsync(
                table, conflictOption, primaryKeySize, emptyTable, archiveSetting, tableArchiver, chunkSize,
                rowPreProcessor, addDateSuffix);
        }

        public Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableAsync(DataTable table,
            ConflictOption conflictOption, int primaryKeySize, bool emptyTable, string where, object[] values,
            ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].CreateOrEmptyOriginalAndSaveTableAsync(table, conflictOption,
                primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, chunkSize, rowPreProcessor,
                addDateSuffix);
        }
    }
}