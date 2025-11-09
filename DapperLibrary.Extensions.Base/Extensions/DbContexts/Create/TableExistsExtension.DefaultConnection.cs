using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public static partial class TableExistsExtension
{
    extension(IDapperContext context)
    {
        public bool TableExists(string tableName)
        {
            return context[context.ConnectionStringToRead].TableExists(tableName);
        }

        public bool TableExists(DataTable dataTable)
        {
            return context[context.ConnectionStringToRead].TableExists(dataTable);
        }

        public Task<bool> TableExistsAsync(string dataTable)
        {
            return context[context.ConnectionStringToRead].TableExistsAsync(dataTable);
        }

        public Task<bool> TableExistsAsync(DataTable dataTable)
        {
            return context[context.ConnectionStringToRead].TableExistsAsync(dataTable);
        }
    }
}