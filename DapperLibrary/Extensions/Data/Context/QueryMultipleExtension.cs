using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context
{
    /// <summary>
    /// QueryMultipleExtension class.
    /// </summary>
    public static class QueryMultipleExtension
    {
        /// <summary>
        /// Queries the Multiple.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static SqlMapper.GridReader QueryMultiple(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QueryMultipleWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the Multiple with connection.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static SqlMapper.GridReader QueryMultipleWithConnection(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return QueryMultipleWithConnectionAsync(dapperContext, connectionStringName, commandText, param,
                transaction, commandTimeout, commandType).Result;
        }

        /// <summary>
        /// Queries the Multiple async.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<SqlMapper.GridReader> QueryMultipleAsync(this DapperContext dapperContext, string commandText, object? param = null,
            DbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return QueryMultipleWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead,
                commandText, param,
                transaction, commandTimeout, commandType);
        }

        /// <summary>
        /// Queries the Multiple with connection asynchronous.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        public static Task<SqlMapper.GridReader> QueryMultipleWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param = null, DbTransaction? transaction = null, int? commandTimeout = null,
            CommandType? commandType = null)
        {
            return DoQueryMultipleWithConnectionAsync(dapperContext, connectionStringName, commandText, param, transaction, commandTimeout, commandType);
        }

        /// <summary>
        /// Does the query Multiple with connection asynchronous.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="connectionStringName">Name of the connection string.</param>
        /// <param name="commandText">The command text.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="commandTimeout">The command timeout.</param>
        /// <param name="commandType">Type of the command.</param>
        /// <returns></returns>
        private static Task<SqlMapper.GridReader> DoQueryMultipleWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
            string commandText, object? param, DbTransaction? transaction, int? commandTimeout, CommandType? commandType)
        {
            SqlMapper.GridReader value;
            var task = new Task<SqlMapper.GridReader>(() =>
            {
                var dbConnection = dapperContext.CreateConnection(connectionStringName);
                value = dbConnection.QueryMultiple(commandText, param, transaction, commandTimeout, commandType);
                return value;
            });
#pragma warning disable CS0618
            task.Start();
#pragma warning restore CS0618
            return task;
        }
    }
}