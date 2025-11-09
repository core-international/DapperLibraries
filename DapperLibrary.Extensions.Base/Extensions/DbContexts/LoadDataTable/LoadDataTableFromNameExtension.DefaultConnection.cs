using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableFromNameExtension
{
    extension(IDapperContext context)
    {
        public (DataTable? Table, string SqlStatement) LoadDataTableFromName(string tableName, 
            bool asInserted = false, string where = "1=1", params object?[] values)
        {
            return LoadDataTableFromName(context[context.ConnectionStringToRead],
                tableName, asInserted, where, values);
        }

        public (DataTable? Table, string SqlStatement) LoadDataTableFromName(string tableName,
            string where = "1=1", params object?[] values)
        {
            return LoadDataTableFromName(context[context.ConnectionStringToRead], tableName, 
                false, where, values);
        }

        public Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameAsync(string tableName, 
            bool asInserted = false, string where = "1=1", params object?[] values)
        {
            return LoadDataTableFromNameAsync(context[context.ConnectionStringToRead],
                tableName, asInserted, where, values);
        }

        public async Task<(DataTable? Table, string SqlStatement)> LoadDataTableFromNameAsync(
            string tableName, string where = "1=1", params object?[] values)
        {
            return await LoadDataTableFromNameAsync(context[context.ConnectionStringToRead], 
                tableName, false, where, values);
        }
    }
}