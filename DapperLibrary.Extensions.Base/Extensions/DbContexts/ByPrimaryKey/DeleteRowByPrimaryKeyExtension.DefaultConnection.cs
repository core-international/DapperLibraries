using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class DeleteRowByPrimaryKeyExtension
{
    extension(IDapperContext dapperContext)
    {
        public void DeleteRowByPrimaryKey(DataRow tableRow, int chunkSize)
        {
            dapperContext[dapperContext.ConnectionStringToRead].DeleteRowByPrimaryKey(tableRow,  
                chunkSize);
        }

        public Task DeleteRowByPrimaryKeyAsync(DataRow tableRow, int chunkSize)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].DeleteRowByPrimaryKeyAsync(tableRow, 
                chunkSize);
        }
    }
}