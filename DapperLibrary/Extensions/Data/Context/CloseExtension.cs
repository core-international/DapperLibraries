using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    /// <summary>
    /// CloseExtension class
    /// </summary>
    public static class CloseExtension
    {

        /// <summary>
        /// Closes the connection when data reader closes.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        public static void CloseConnectionWhenDataReaderCloses(this DapperContext dapperContext)
        {
            dapperContext.CommandBehavior = CommandBehavior.CloseConnection;
        }

        /// <summary>
        /// Closes the connection as soon as possible.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        public static void CloseConnectionAsSoonAsPossible(this DapperContext dapperContext)
        {
            dapperContext.CommandBehavior = CommandBehavior.Default;
        }
    }
}
