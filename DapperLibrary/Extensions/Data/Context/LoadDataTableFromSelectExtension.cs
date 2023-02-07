using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context
{
    public static partial class LoadDataTableFromSelectExtension
    {
        /// <summary>
        ///     Loads the table from select.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns></returns>
        public static DataTable LoadDataTableFromSelectWithConnection(this DapperContext context,
            string connectionStringName, string select,
            params object[] values)
        {
            return context.Run(() => context.LoadDataTableFromSelectWithConnectionAsync(connectionStringName, select, values)).Result;
        }

        /// <summary>
        ///     Loads the table from select.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="select">The select.</param>
        /// <param name="values">The values.</param>
        /// <returns>DataTable.</returns>
        public static async Task<DataTable> LoadDataTableFromSelectWithConnectionAsync(this DapperContext context,
            string connectionStringName, string select,
            params object[] values)
        {
            using var dataReader = await context.GetDataReaderWithConnectionAsync(connectionStringName, select, values);
            var table = new DataTable();
            if (dataReader != null)
            {
                table.Load(dataReader);
            }

            return table;
        }
    }
}