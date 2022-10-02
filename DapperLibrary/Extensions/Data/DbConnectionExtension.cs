#if NETSTANDARD || NET45 || NET40
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif
using System;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     DbConnectionExtension class.
/// </summary>
public static class DbConnectionExtension
{
    /// <summary>
    ///     Creates the table if not exists.
    /// </summary>
    /// <param name="dbConnection">The database connection.</param>
    /// <param name="loadedEntityTable">The loaded table.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="logger">The logger.</param>
    /// <returns>IDbCommand.</returns>
    public static IDbCommand CreateTableIfNotExists(this IDbConnection dbConnection,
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
                dbConnection.Open();
            }

            dbCommand.ExecuteNonQuery();
            if (isClosed)
            {
                dbConnection.Close();
            }
        }

        return dbCommand;
    }

    /// <summary>
    ///     Executes the reader.
    /// </summary>
    /// <param name="dbConnection">The database connection.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="commandBehavior">The command behavior.</param>
    /// <returns>DbDataReader.</returns>
    public static DbDataReader ExecuteReader(this DbConnection dbConnection, string commandText,
        CommandBehavior commandBehavior)
    {
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = commandText;
        return dbCommand.ExecuteReader(commandBehavior);
    }

    /// <summary>
    ///     Checks if the table exists.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
    /// <exception cref="System.ArgumentException">connection</exception>
    /// <exception cref="System.ApplicationException">
    ///     Failed to spot which column holds the names of the tables in the
    ///     dictionary-table of the DB
    /// </exception>
    public static bool TableExists(this IDbConnection connection, string tableName)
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

        var tableInfoOnTables = ((DbConnection)connection) //0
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

        var tableExists = ((DbConnection)connection).GetSchema("Tables", constraints)?.Rows.Count > 0;
        if (isClosed)
        {
            connection.Close();
        }

        return tableExists;
    }
}