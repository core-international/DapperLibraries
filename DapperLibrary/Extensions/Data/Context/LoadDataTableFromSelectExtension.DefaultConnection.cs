using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class LoadDataTableFromSelectExtension
    {
        /// <summary>
        ///     Loads the table from select.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>DataTable.</returns>
        public static DataTable LoadDataTableFromSelect(this DapperContext context, string select,
            params object[] values)
        {
            return context.LoadDataTableFromSelectWithConnection(context.ConnectionStringToRead, select, values);
        }

        /// <summary>
        ///     Loads the table from select asynchronous.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>Task&lt;DataTable&gt;.</returns>
        public static Task<DataTable> LoadDataTableFromSelectAsync(this DapperContext context, string select,
            params object[] values)
        {
            return context.LoadDataTableFromSelectWithConnectionAsync(context.ConnectionStringToRead, select, values);
        }
    }
}