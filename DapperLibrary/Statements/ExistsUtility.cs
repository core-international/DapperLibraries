using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Statements;

public static class ExistsUtility
{
    public static async Task<string> CreateDataTableAsync(DbCommand dbCommand, DataTable dataTable, int primaryKeySize,
        DatabaseModel databaseModel, ILogger? logger, bool pauseExecution)
    {
        var createTableSql = databaseModel.GetCreateTableSql(dataTable, primaryKeySize, logger);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsyncInternal();
        }

        dbCommand.CommandText = createTableSql;
        if (!pauseExecution)
        {
            await dbCommand.ExecuteNonQueryAsync();
        }
        CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{dataTable.TableName}");
        CacheUtility.Instance.RemoveValueFromCache("Tables");
        if (notOpen)
        {
            connection.CloseConnection();
        }
        return createTableSql;
    }

    public static async Task<string> EmptyDataTableAsync(DbCommand dbCommand, DatabaseModel databaseModel,
        ParameterModel parameterModel, string tableName, string where, object[] values, bool pauseExecution)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        dbCommand.PrepareCommandParameters(parameterModel, dbCommand.CommandText, values);
        if (databaseModel.DumpCommand)
        {
            databaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
        }
        try
        {
            if (!pauseExecution)
            {
                await dbCommand.ExecuteNonQueryAsync();
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpCommand(), e);
        }
        return dbCommand.CommandText;
    }

    public static async Task<bool> TableExistsAsync(DbConnection connection, string tableName)
    {
        if (connection == null)
        {
            throw new ArgumentException(nameof(connection));
        }

        var isClosed = connection.State == ConnectionState.Closed;
        if (isClosed)
        {
            await connection.OpenAsync();
        }

        var tableInfoOnTables = CacheUtility.Instance.GetValueFromCache("Tables", () => connection.GetSchema("Tables"))
            .Columns
            .Cast<DataColumn>()
            .Select(x => x.ColumnName?.ToLowerInvariant() ?? "")
            .ToList();

        var tableNameColumnIndex = tableInfoOnTables.FindIndex(x =>
            x.Contains("table".ToLowerInvariant()) && x.Contains("name".ToLowerInvariant()));
        tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("table".ToLowerInvariant()))
            : tableNameColumnIndex; tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("name".ToLowerInvariant()))
            : tableNameColumnIndex;
        if (tableNameColumnIndex == -1)
        {
            throw new ApplicationException(
                "Failed to spot which column holds the names of the tables in the dictionary-table of the DB");
        }

        var constraints = new string[tableNameColumnIndex + 1];
        constraints[tableNameColumnIndex] = tableName;

        var tableExists = CacheUtility.Instance
            .GetValueFromCache($"TablesConstraints_{tableName}", () => connection.GetSchema("Tables", constraints))?.Rows
            .Count > 0;
        if (isClosed)
        {
            connection.CloseConnection();
        }

        return tableExists;
    }
}