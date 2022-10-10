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
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>DataTable.</returns>
        public static DataTable LoadTableFromSelect(this DapperContext context, string select,
            params object[] values)
        {
            return context.LoadTableFromSelectWithConnection(context.ConnectionStringToRead, select, values);
        }

        /// <summary>
        /// Loads the table from select asynchronous.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>Task&lt;DataTable&gt;.</returns>
        public static Task<DataTable> LoadTableFromSelectAsync(this DapperContext context, string select,
            params object[] values)
        {
            return context.LoadTableFromSelectWithConnectionAsync(context.ConnectionStringToRead, select, values);
        }
    }
}
