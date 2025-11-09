using DapperLibrary.Cache;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

public static partial class CreateTableIfNotExistsExtension
{
    extension(IDapperContext context)
    {
        public bool CreateDataTableIfNotExists(DataTable? dataTable, int primaryKeySize = 100)
        {
            return context[context.ConnectionStringToRead].CreateTableIfNotExists(dataTable, primaryKeySize);
        }

        public Task<bool> CreateDataTableIfNotExistsAsync(DataTable? dataTable, 
            int primaryKeySize = 100)
        {
            return context[context.ConnectionStringToRead].CreateTableIfNotExistsAsync(dataTable, primaryKeySize);
        }
    }
}