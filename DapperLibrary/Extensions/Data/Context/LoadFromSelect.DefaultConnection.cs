using DapperLibrary.DbContexts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class LoadFromSelect
    {
        /// <summary>
        ///     Loads the table from select.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>DataTable.</returns>
        public static async Task<DataTable> LoadTableFromSelectWithConnectionAsync(this DapperContext context, string connectionStringName, string select,
            params object[] values)
        {
            var dataReader = await context.GetDataReaderWithConnectionAsync(connectionStringName, select, values);
            var table = new DataTable();
            table.Load(dataReader);
            dataReader.Close();
            return table;
        }

        /// <summary>
        /// Loads the table from select.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns></returns>
        public static DataTable LoadTableFromSelectWithConnection(this DapperContext context,
            string connectionStringName, string select,
            params object[] values)
        {
            return context.LoadTableFromSelectWithConnectionAsync(connectionStringName, select, values).Result;
        }
    }
}
