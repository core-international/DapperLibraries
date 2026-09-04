using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Model;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary;

internal static class ExistsExtension
{
    public static async Task<string> CreateDataTableAsync(this DbCommand dbCommand, DataTable? dataTable, 
        int primaryKeySize, IDatabaseModel databaseModel, ILogger? logger, bool pauseExecution, IRunner? dapperTask = null)
    {
        var createTableSql = databaseModel.GetCreateTableSql(dataTable, primaryKeySize);
        var connection = dbCommand.Connection;
        var notOpen = connection.State != ConnectionState.Open;
        if (notOpen)
        {
            await connection.OpenAsyncInternal(dapperTask);
        }

        dbCommand.CommandText = createTableSql;
        if (!pauseExecution)
        {
            await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                dapperTask
#endif
            );
        }

        var tableName = dataTable?.TableName;
        if (tableName != null)
        {
            CacheUtility.Instance.RemoveValueFromCacheContaining(tableName, dbCommand.Connection.ConnectionString);
            CacheUtility.Instance.RemoveValueFromCache($"TablesConstraints_{tableName}");
        }
        CacheUtility.Instance.RemoveValueFromCache("Tables");
        CacheUtility.RemoveSchemaListingsFromCache();
        if (notOpen)
        {
            connection.CloseConnection();
        }
        return createTableSql;
    }

    public static async Task<string> EmptyDataTableAsync(this DbCommand dbCommand, IDatabaseModel databaseModel,
        ParameterModel parameterModel, string tableName, string where, object?[] values, bool pauseExecution, IRunner? dapperTask)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        dbCommand.CommandText = $"delete from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        dbCommand.PrepareCommandParameters(databaseModel, parameterModel, dbCommand.CommandText, values);
        if (databaseModel.DumpCommand)
        {
            databaseModel.AppendDumpedCommand(dbCommand.DumpCommand());
        }
        try
        {
            if (!pauseExecution)
            {
                await dbCommand.ExecuteNonQueryAsync(
#if NET35 || NET40
                    dapperTask
#endif
                );
                if (values != null)
                {
                    databaseModel.SetOutputParameterValues(values!, dbCommand);
                }
            }
        }
        catch (Exception e)
        {
            throw new DapperContextException(dbCommand.DumpErrorInCommand(), e);
        }
        return dbCommand.CommandText;
    }

    public static async Task<bool> TableExistsAsync(this DbConnection connection, string tableName, IRunner? dapperTask)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var isClosed = connection.State == ConnectionState.Closed;
        if (isClosed)
        {
#if NET35 || NET40
            await connection.OpenAsync(dapperTask);
#else
            await connection.OpenAsync();
#endif
        }

        DataTable GetValue()
        {
            return connection.GetSchema("Tables");
        }

        var tableInfoOnTables = CacheUtility.Instance.GetValueFromCache("Tables", GetValue)?
            .Columns
            .Cast<DataColumn>()
            .Select(x => x.ColumnName?.ToLowerInvariant() ?? string.Empty)
            .ToList() ?? new List<string>();

        var tableNameColumnIndex = tableInfoOnTables.FindIndex(x =>
            x.Contains("table".ToLowerInvariant()) && x.Contains("name".ToLowerInvariant()));
        tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("table".ToLowerInvariant()))
            : tableNameColumnIndex; tableNameColumnIndex = tableNameColumnIndex == -1
            ? tableInfoOnTables.FindIndex(x => x.Contains("name".ToLowerInvariant()))
            : tableNameColumnIndex;
        if (tableNameColumnIndex == -1)
        {
            return false;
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