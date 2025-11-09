using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    extension(IDapperContext dapperContext)
    {
        public int DeleteRowsByPrimaryKeys(DataTable? dataTable, int chunkSize=100)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].DeleteRowsByPrimaryKeys( 
                dataTable, chunkSize);
        }

        public Task<int> DeleteRowsByPrimaryKeysAsync(DataTable? dataTable, int chunkSize=100)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].DeleteRowsByPrimaryKeysAsync(
                dataTable, chunkSize);
        }
    }
}