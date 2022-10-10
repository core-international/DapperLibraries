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
        /// Loads the table as inserted.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="where">The where.</param>
        /// <returns></returns>
        public static DataTable LoadTableAsInsertedWithConnection(this DapperContext context, string connectionStringName,
            string tableName, string where = "1=1", params object[] values)
        {
            return context.LoadTableWithConnection(connectionStringName, tableName, true, where, values);
        }

        /// <summary>
        ///     Loads the table as inserted.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="where">The where.</param>
        /// <returns>DataTable.</returns>
        public static async Task<DataTable> LoadTableAsInsertedWithConnectionAsync(this DapperContext context, string connectionStringName,
            string tableName, string where = "1=1")
        {
            return await context.LoadTableWithConnectionAsync(connectionStringName, tableName, true, where);
        }
    }
}
