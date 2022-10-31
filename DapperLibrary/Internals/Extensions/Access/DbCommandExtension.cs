using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Create;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40 || NET5_0 || NET6_0
using ILogger = Microsoft.Extensions.Logging.ILogger;

#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Internals.Extensions.Access;

/// <summary>
///     DbCommandExtension class.
/// </summary>
internal static class DbCommandExtension
{

#if NET35 || NET45 || NET5_0 || NET6_0
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand)
    {
        T? executeScalarAsync = default(T);
        var task = new Task(() => { executeScalarAsync = (T)dbCommand.ExecuteScalar(); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
        return executeScalarAsync ?? default(T);
    }

#endif

#if NET35 || NET40
    /// <summary>
    /// Executes the reader asynchronous.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandBehavior">The command behavior.</param>
    /// <returns></returns>
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbCommand dbCommand, CommandBehavior commandBehavior)
    {
        var connection = dbCommand.Connection;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        var task = new Task<DbDataReader>(() => dbCommand.ExecuteReader(commandBehavior));
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }

#endif

    /// <summary>
    ///     Creates the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTable(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, ILogger? logger)
    {
        dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, logger).Wait();
    }

    /// <summary>
    ///     Creates the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static async Task CreateDataTableAsync(this DbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, ILogger? logger)
    {
        var createTableSql = dataTable.GetCreateTableSql(primaryKeySize, logger);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsync();
        }

        dbCommand.CommandText = createTableSql;
        await dbCommand.ExecuteNonQueryAsync();
        if (notOpen)
        {
            connection.CloseConnection();
        }
    }

    /// <summary>
    ///     Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="parameterModel"></param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static void EmptyDataTable(this DbCommand dbCommand, ParameterModel parameterModel, string tableName, string where, params object[] values)
    {
        dbCommand.EmptyDataTableAsync(parameterModel, tableName, where, values).Wait();
    }

    /// <summary>
    ///     Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="parameterModel"></param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static async Task EmptyDataTableAsync(this DbCommand dbCommand, ParameterModel parameterModel, string tableName, string where,
        params object[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {tableName.EncloseInIdentifiers()} where {where}";
        dbCommand.PrepareCommandParameters(parameterModel, dbCommand.CommandText, values);
        await dbCommand.ExecuteNonQueryAsync();
    }

#if NET35 || NET40
    public static async Task<int> ExecuteNonQueryAsync(this DbCommand dbCommand)
    {
        var task = new Task<int>(dbCommand.ExecuteNonQuery);
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }
#endif

#if NET35 || NET40
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbCommand dbCommand)
    {
        var task = new Task<DbDataReader>(() => dbCommand.ExecuteReader(CommandBehaviorContainer.Instance.CommandBehavior));
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }

#endif

#if NET40 || NETSTANDARD
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand)
    {
        object? executeScalar = default;
        var task = new Task(() => { executeScalar = dbCommand.ExecuteScalar(); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
        return (T?)(executeScalar == System.DBNull.Value ? default(T) : executeScalar);
    }
#endif

    /// <summary>
    ///     Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="parameterModel"></param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    public static string PrepareCommandParameters(this DbCommand dbCommand, ParameterModel parameterModel, string commandText, object[] values)
    {
        return parameterModel.PrepareCommandParameters.Invoke(dbCommand, commandText, values);
    }
}