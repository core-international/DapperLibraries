using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    /// <summary>
    /// QuerySingleOrDefaultExtension class.
    /// </summary>
    public static class QuerySingleOrDefaultExtension
    {
        /// <summary>
        /// Queries the single or default.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static T? QuerySingleOrDefault<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the single or default with connection.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static T? QuerySingleOrDefaultWithConnection<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return QuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the single or default async.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<T?> QuerySingleOrDefaultAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
                commandText, param,
                transaction, commandTimeout, commandType);
        }

        /// <summary>
        /// Queries the single or default with connection asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<T?> QuerySingleOrDefaultWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return DoQuerySingleOrDefaultWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout??int.MaxValue, commandType);
        }

        /// <summary>
        /// Does the query single or default with connection asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        private static Task<T?> DoQuerySingleOrDefaultWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param, DbTransaction? transaction
            , int commandTimeout
            , CommandType? commandType)
        {
            T value;
            var task = new Task<T?>(() =>
            {
                var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
                value = dbConnection.Query<T>(commandText, param, transaction, commandType??CommandType.Text).FirstOrDefault();
#else
                value = dbConnection.QuerySingleOrDefault<T>(commandText, param, transaction, commandTimeout, commandType);
#endif
                return value;
            });
#pragma warning disable CS0618
            task.Start();
#pragma warning restore CS0618
            return task;
        }
    }
}