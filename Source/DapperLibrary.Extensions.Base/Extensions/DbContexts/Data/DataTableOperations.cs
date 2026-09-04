using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts;

public static class DataTableOperations
{
    extension(IDapperContext context)
    {
        public Task<int> ProcessUpdatedAndInsertedRowsAsync(DataTable originalTable,
            DataTable updatedTable, string? tableName, string[]? primaryKeys = null, int n = 0)
        {
            return DataTableOperationsInternal.ProcessUpdatedAndInsertedRowsAsync(context, originalTable, updatedTable, tableName, primaryKeys, n);
        }

        public string[] SetPrimaryKeysToTables(string? tableName, DataTable table)
        {
            return context.SetPrimaryKeysToTables(tableName, table, null);
        }

        public async Task<(int N, string[] PrimaryKeys)> DeleteMissingRowsFromOriginalTableAsync(DataTable originalTable, DataTable updatedTable,
            string? tableName = null)
        {
            return await DataTableOperationsInternal.DeleteMissingRowsFromOriginalTableAsync(context, originalTable, updatedTable, tableName);
        }
    }
}