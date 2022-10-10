using System.Threading.Tasks;
#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Extensions.Data.Create;

namespace DapperLibrary.Extensions.Data.Access;

/// <summary>
///     DbConnectionExtension class.
/// </summary>
public static class DbConnectionExtension
{

#if NET35 || NET40

    public static async Task OpenAsync(this DbConnection connection)
    {
        var task = new Task(connection.Open);
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
    }

#endif

#if NET35 || NET40
    public static async Task<DbDataReader> ExecuteReaderAsync(this DbConnection connection, string commandText)
    {
        DbCommand dbCommand = connection.CreateCommand();
        dbCommand.CommandText = commandText;
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }
        var task = new Task<DbDataReader>(() => { return dbCommand.ExecuteReader(CommandBehavior.CloseConnection); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        return await task;
    }

#endif

    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dbConnection">The database connection.</param>
    /// <param name="loadedEntityTable">The loaded table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>DbCommand.</returns>
    public static async Task<DbCommand> CreateTableIfNotExistsAsync(this DbConnection dbConnection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, ILogger? logger)
    {
        var dbCommand = dbConnection.CreateCommand();
        if (!dbConnection.TableExists(tableName))
        {
            var dataTable = loadedEntityTable.Clone();
            dataTable.TableName = tableName;
            dbCommand.CommandText = dataTable.GetCreateTableSql(primaryKeySize, logger);
            var isClosed = dbConnection.State != ConnectionState.Open;
            if (isClosed)
            {
                await dbConnection.OpenAsync();
            }

            await dbCommand.ExecuteNonQueryAsync();
            if (isClosed)
            {
                dbConnection.Close();
            }
        }

        return dbCommand;
    }

    /// <summary>
    /// Creates the table if not exists.
    /// </summary>
    /// <param name="dbConnection">The database connection.</param>
    /// <param name="loadedEntityTable">The loaded entity table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static DbCommand CreateTableIfNotExists(this DbConnection dbConnection,
        DataTable loadedEntityTable, string tableName, int primaryKeySize, ILogger? logger)
    {
        return dbConnection.CreateTableIfNotExistsAsync(loadedEntityTable, tableName, primaryKeySize, logger).Result;
    }

    /// <summary>
    ///     Checks if the table exists.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
    /// <exception cref="ArgumentException">connection</exception>
    /// <exception cref="ApplicationException">
    ///     Failed to spot which column holds the names of the tables in the
    ///     dictionary-table of the DB
    /// </exception>
    public static bool TableExists(this DbConnection connection, string tableName)
    {
        if (connection == null)
        {
            throw new ArgumentException(nameof(connection));
        }

        var isClosed = connection.State == ConnectionState.Closed;
        if (isClosed)
        {
            connection.Open();
        }

        var tableInfoOnTables = connection //0
            .GetSchema("Tables")
            .Columns
            .Cast<DataColumn>()
            .Select(x => x.ColumnName?.ToLowerInvariant() ?? "")
            .ToList();

        var tableNameColumnIndex = tableInfoOnTables.FindIndex(x =>
            x.Contains("table".ToLowerInvariant()) && x.Contains("name".ToLowerInvariant())); //order
        tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("table".ToLowerInvariant()))
            : tableNameColumnIndex; //order
        tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("name".ToLowerInvariant()))
            : tableNameColumnIndex; //order

        if (tableNameColumnIndex == -1)
        {
            throw new ApplicationException(
                "Failed to spot which column holds the names of the tables in the dictionary-table of the DB");
        }

        var constraints = new string[tableNameColumnIndex + 1];
        constraints[tableNameColumnIndex] = tableName;

        var tableExists = connection.GetSchema("Tables", constraints)?.Rows.Count > 0;
        if (isClosed)
        {
            connection.Close();
        }

        return tableExists;
    }
}