using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class CreateTableExtension
{
    extension(IDapperContext context)
    {
        public async Task<DbCommand> CreateTableIfNotExistsAsync(string tableName, DataTable dataTable, int primaryKeySize)
        {
            var dbConnection = ((DapperContext)context).CreateConnection(context.ConnectionStringToRead);
            var command = await dbConnection.CreateTableIfNotExistsAsync(dataTable, tableName, 
                primaryKeySize, context.DatabaseModel, context.PauseExecution, ((DapperContext)context).Runner, 
                ((DapperContext)context).Transaction, context.CommandTimeout, context.DatabaseModel.Logger);
#pragma warning disable CS8603
            return command;
#pragma warning restore CS8603
        }

        public IDbCommand? CreateTableIfNotExists(string tableName, DataTable dataTable, int primaryKeySize)
        {
            return CreateTableIfNotExists(context[context.ConnectionStringToRead], dataTable,
                tableName, primaryKeySize);
        }
    }

}