using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    /// <summary>
    /// QuerySingleExtension class.
    /// </summary>
    public static class QuerySingleExtension
    {
        /// <summary>
        /// Queries the single.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static T QuerySingle<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QuerySingleWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the single with connection.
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
        public static T QuerySingleWithConnection<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return QuerySingleWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the single async.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<T> QuerySingleAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QuerySingleWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
                commandText, param,
                transaction, commandTimeout, commandType);
        }

        /// <summary>
        /// Queries the single with connection asynchronous.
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
        public static Task<T> QuerySingleWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return DoQuerySingleWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout??int.MaxValue, commandType);
        }

        /// <summary>
        /// Does the query single with connection asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        private static Task<T> DoQuerySingleWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param, DbTransaction? transaction
            , int commandTimeout
            , CommandType? commandType)
        {
            T value;
            var task = new Task<T>(() =>
            {
                var dbConnection = dapperContext.CreateConnection(connectionStringName);
#if NET35
                value = dbConnection.Query<T>(commandText, param, transaction, commandType ?? CommandType.Text).FirstOrDefault();
#else
                value = dbConnection.QuerySingle<T>(commandText, param, transaction, commandTimeout, commandType);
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