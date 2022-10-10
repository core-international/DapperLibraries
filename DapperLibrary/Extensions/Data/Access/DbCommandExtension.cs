#if NET35 || NET40
using System.Threading.Tasks;
using System;
#endif
using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;
#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Create;

using DapperLibrary.Extensions.Data.Access;
using DapperLibrary;
using DapperLibrary.Extensions;
using DapperLibrary.Extensions.Data;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
using DapperLibrary.Extensions.Data.Create;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary;
using DapperLibrary.Extensions;
using DapperLibrary.Extensions.Data;
#endif

namespace DapperLibrary.Extensions.Data.Access;

/// <summary>
///     DbCommandExtension class.
/// </summary>
public static class DbCommandExtension
{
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
        var notOpen = dbCommand.Connection.State != ConnectionState.Open;
#if !NET35 && !NET40
        if (notOpen)
        {
            await dbCommand.Connection.OpenAsync();
        }

        dbCommand.CommandText = createTableSql;
        await dbCommand.ExecuteNonQueryAsync();
#else
        if (notOpen)
        {
            dbCommand.Connection.Open();
        }

        dbCommand.CommandText = createTableSql;
        await dbCommand.ExecuteReaderAsync();
#endif
        if (notOpen)
        {
            dbCommand.Connection.Close();
        }
    }

#if NET35 || NET40
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbCommand dbCommand)
    {
        var task = new Task<DbDataReader>(() => { return dbCommand.ExecuteReader(); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }

#endif

#if NET35 || NET40
    public static async Task<T?> ExecuteScalarAsync<T>(this DbCommand dbCommand)
    {
        object? executeScalar = default;
        var task = new Task(() => { executeScalar = dbCommand.ExecuteScalar(); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
        return (T?)(executeScalar == DBNull.Value ? default(T) : executeScalar);
    }
#endif

    /// <summary>
    /// Creates the data table.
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
    /// Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static async Task EmptyDataTableAsync(this DbCommand dbCommand, string tableName, string where, params object[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }
        dbCommand.CommandText = $"delete from {tableName.EncloseInIdentifiers()} where {where}";
        dbCommand.PrepareCommandParameters(dbCommand.CommandText, values);
        await dbCommand.ExecuteNonQueryAsync();
    }

#if NET35 || NET40
    public static async Task<int> ExecuteNonQueryAsync(this DbCommand dbCommand)
    {
        var task = new Task<int>(() => { return dbCommand.ExecuteNonQuery(); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }
#endif

    /// <summary>
    /// Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static void EmptyDataTable(this DbCommand dbCommand, string tableName, string where, params object[] values)
    {
        dbCommand.EmptyDataTableAsync(tableName, where, values).Wait();
    }

    /// <summary>
    ///     Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    public static string PrepareCommandParameters(this DbCommand dbCommand, string commandText, object[] values)
    {
        return ParameterModel.Instance.PrepareCommandParameters.Invoke(dbCommand, commandText, values);
    }
}