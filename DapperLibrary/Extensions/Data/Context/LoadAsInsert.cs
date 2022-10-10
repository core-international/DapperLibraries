using DapperLibrary.DbContexts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class LoadAsInsert
    {
        /// <summary>
        ///     Loads the table as inserted.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="where">The where.</param>
        /// <returns>DataTable.</returns>
        public static DataTable LoadTableAsInserted(this DapperContext context,
            string tableName, string where = "1=1")
        {
            return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, true, where);
        }

        public static Task<DataTable> LoadTableAsInsertedAsync(this DapperContext context,
            string tableName, string where = "1=1")
        {
            return context.LoadTableWithConnectionAsync(context.ConnectionStringToRead, tableName, true, where);
        }
    }
}
