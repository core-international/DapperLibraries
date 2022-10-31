using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    /// <summary>
    /// QueryExtension class.
    /// </summary>
    public static class QueryExtension
    {
        /// <summary>
        /// Queries the specified command text.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="buffered">if set to <c>true</c> [buffered].</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static IEnumerable<T> Query<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QueryWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead, commandText, param,
                transaction, buffered, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the with connection.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="buffered">if set to <c>true</c> [buffered].</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static IEnumerable<T> QueryWithConnection<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return QueryWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param,
                transaction, buffered, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="buffered">if set to <c>true</c> [buffered].</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<IEnumerable<T>> QueryAsync<T>(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QueryWithConnectionAsync<T>(dapperContext, dapperContext.ConnectionStringToRead,
                commandText, param,
                transaction, buffered, commandTimeout, commandType);
        }

        /// <summary>
        /// Queries the with connection asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="buffered">if set to <c>true</c> [buffered].</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<IEnumerable<T>> QueryWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, bool buffered=true, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return DoQueryWithConnectionAsync<T>(dapperContext, connectionStringName, commandText, param, transaction, buffered, commandTimeout, commandType);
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
        /// <param name="buffered"></param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        private static Task<IEnumerable<T>> DoQueryWithConnectionAsync<T>(this DapperContext dapperContext,
            string connectionStringName,
            string commandText, object? param, DbTransaction? transaction, bool buffered, int? commandTimeout,
            CommandType? commandType)
        {
            IEnumerable<T> value;
            var task = new Task<IEnumerable<T>>(() =>
            {
                var dbConnection = dapperContext.CreateConnection(connectionStringName);
                value = dbConnection.Query<T>(commandText, param, transaction, buffered, commandTimeout, commandType ?? CommandType.Text);
                return value;
            });
#pragma warning disable CS0618
            task.Start();
#pragma warning restore CS0618
            return task;
        }
    }
}