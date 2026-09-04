using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;

namespace DapperLibrary.SqlServer.Extensions;

public static class RestoreExtension
{
    public static async Task RestoreDatabaseFromBackupAsync(this IDapperContext context, string targetDatabaseName, string backupPath)
    {
        var files = await GetLogicalFileNames(context, backupPath);

        var (dataPath, logPath) = await GetDefaultPaths(context);

#pragma warning disable CS8604
        var moveClauses = GetMoveClauses(targetDatabaseName, files, logPath, dataPath);
#pragma warning restore CS8604

        var restoreSql = GetRestoreSql(targetDatabaseName, backupPath, moveClauses);

        await context.Operations.SetDataAsync(restoreSql);
        foreach (var connection in ((DapperContext)context).Connections)
        {
            foreach (var tuple in connection.Value)
            {
                var closeAsync = tuple.DataReader?.CloseAsync();
                if (closeAsync != null)
                {
                    await closeAsync;
                }
#if !NETSTANDARD2_1
                tuple.Connection.Close();
#else
                await tuple.Connection.CloseAsync();
#endif
            }
        }

        ((DapperContext)context).Connections.Clear();

        ((DapperContext)context).ConnectionStringSettings = new DapperConnectionStringSettings(
            ((DapperContext)context).ConnectionStrings.Current.Name,
            ((DapperContext)context).ConnectionStrings.Current.ConnectionString +
            $";Initial Catalog={targetDatabaseName}",
            ((DapperContext)context).ConnectionStrings.Current.ProviderName);
    }

    private static async Task<List<(string LogicalName, string Type)>> GetLogicalFileNames(IDapperContext context,
        string containerBackupPath)
    {
        var reader = await context.Operations.GetDataReaderAsync(
            $"RESTORE FILELISTONLY FROM DISK = N'{containerBackupPath}'");

        var files = new List<(string LogicalName, string Type)>();
#if NETSTANDARD
        while (reader != null && await reader.ReadAsync())
#else
        while (reader != null && reader.Read())
#endif
        {
            files.Add((reader["LogicalName"].ToString(), reader["Type"].ToString()));
        }

        if (reader != null)
        {
            await reader.CloseAsync();
        }

        return files;
    }

    private static async Task<(string dataPath, string logPath)> GetDefaultPaths(IDapperContext context)
    {
        string dataPath = string.Empty, logPath = string.Empty;
#if NETSTANDARD2_1
        await
#endif
            using (var r = await context.Operations.GetDataReaderAsync(
                       "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(4000)), " +
                       "CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(4000));"))
        {
            if (r != null)
            {
#if NETSTANDARD
                await r.ReadAsync();
#else
                r.Read();
#endif
                dataPath = r.GetString(0);
                logPath = r.GetString(1);
            }
        }

        return (dataPath??string.Empty, logPath??string.Empty);
    }

    private static string GetRestoreSql(string targetDatabaseName, string containerBackupPath, string moveClauses)
    {
        var restoreSql = $@"
        RESTORE DATABASE [{targetDatabaseName}]
        FROM DISK = N'{containerBackupPath}'
        WITH {moveClauses}, REPLACE;";
        return restoreSql;
    }

    private static string GetMoveClauses(string targetDatabaseName, List<(string LogicalName, string Type)> files,
        string logPath, string dataPath)
    {
        var moveClauses = string.Join(",\n",
            files.Select(f =>
                $"MOVE '{f.LogicalName}' TO N'" +
                $"{(f.Type == "L" ? logPath : dataPath)}{targetDatabaseName}" +
                $"{(f.Type == "L" ? "_log.ldf" : ".mdf")}'").ToArray());
        return moveClauses;
    }

}