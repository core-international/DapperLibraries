#if NET5_0_OR_GREATER
using System;
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;

using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CoreLibrary.Logging;
using DapperLibrary.DbContexts;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace DapperLibrary.MockSqlServer.Docker;

public static class MsSqlContainerExtensions
{
    // Try to get the container id from known property names using reflection
    private static string GetContainerId(object container)
    {
        if (container == null) throw new ArgumentNullException(nameof(container));

        var type = container.GetType();
        // Common property names across Testcontainers versions
        var propsToTry = new[] { "Id", "ContainerId", "Container", "DockerContainerId" };

        foreach (var name in propsToTry)
        {
            var p = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p != null)
            {
                var val = p.GetValue(container);
                if (val != null)
                {
                    return val.ToString()!;
                }
            }
        }

        // If nothing found, try ToString (fallback)
        return container.ToString()!;
    }

    private static async Task<(string stdout, string stderr)> RunProcessAsync(string fileName, string args)
    {                          
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var p = Process.Start(psi);
        if (p == null) throw new InvalidOperationException($"Could not start process {fileName}");

        string stdout = await p.StandardOutput.ReadToEndAsync();
        string stderr = await p.StandardError.ReadToEndAsync();

        await p.WaitForExitAsync();

        if (p.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Process {fileName} {args} exited with code {p.ExitCode}. Stdout: {stdout}\nStderr: {stderr}");
        }
        return (stdout, stderr);
    }

    public static async Task RestoreDatabaseFromBackupAsync(
        this MsSqlContainer container,
        IDapperContext context,
        string localBackupPath,
        string? targetDatabaseName=null)
    {
        if (targetDatabaseName == null)
        {
            targetDatabaseName = Guid.NewGuid().ToString();
        }
        if (!File.Exists(localBackupPath))
            throw new FileNotFoundException("Backup file not found.", localBackupPath);

        // 1) Copy .bak into container using docker cp
        var containerId = GetContainerId(container);
        var containerBackupDir = "/var/opt/mssql/backup";
        var containerBackupPath = $"{containerBackupDir}/{Path.GetFileName(localBackupPath)}";

        // Ensure the container backup dir exists (exec mkdir -p)
        // Using docker exec to create the folder
        var(output, err)=await RunProcessAsync("docker", $"exec {containerId} mkdir -p {containerBackupDir}");
        if(!string.IsNullOrEmpty(output))await LoggerFactory.Instance.InfoAsync(output);
        if(!string.IsNullOrEmpty(err))await LoggerFactory.Instance.ErrorAsync(err);

        // Use docker cp to copy the local file into the container
        // Syntax: docker cp <src> <containerId>:<dest>
        (output, err) =await RunProcessAsync("docker", $"cp \"{localBackupPath}\" {containerId}:\"{containerBackupPath}\"");
        if (!string.IsNullOrEmpty(output)) await LoggerFactory.Instance.InfoAsync(output);
        if (!string.IsNullOrEmpty(err)) await LoggerFactory.Instance.ErrorAsync(err);


        // 1. Get logical file names
        var reader = await context.GetDataReaderAsync($"RESTORE FILELISTONLY FROM DISK = N'{containerBackupPath}'");

        var files = new List<(string LogicalName, string Type)>();
        while (await reader!.ReadAsync())
            files.Add((reader["LogicalName"].ToString()!, reader["Type"].ToString()!));
        await reader.CloseAsync();

        // 2. Get default paths
        string dataPath, logPath;
        await using (var r = await context.GetDataReaderAsync("SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(4000)), " +
                                                              "CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(4000));"))
        {
            await r!.ReadAsync();
            dataPath = r.GetString(0);
            logPath = r.GetString(1);
        }

        // 3. Build MOVE clauses dynamically
        var moveClauses = string.Join(",\n",
            files.Select(f =>
                $"MOVE '{f.LogicalName}' TO N'" +
                $"{(f.Type == "L" ? logPath : dataPath)}{targetDatabaseName}" +
                $"{(f.Type == "L" ? "_log.ldf" : ".mdf")}'"));

        // 4. Restore
        var restoreSql = $@"
        RESTORE DATABASE [{targetDatabaseName}]
        FROM DISK = N'{containerBackupPath}'
        WITH {moveClauses}, REPLACE;";

        await context.SetDataAsync(restoreSql);
        foreach (var connection in context.Connections)
        {
            foreach (var tuple in connection.Value)
            {
                var closeAsync = tuple.Item2?.CloseAsync();
                if (closeAsync != null)
                {
                    await closeAsync;
                }
                await tuple.Item1.CloseAsync();
            }
        }

        context.Connections.Clear();

        ((IDapperContextUsingParameters)context).ConnectionStringModel = new ConnectionModelAlias(
            context.ConnectionString.Current.Name,
            context.ConnectionString.Current.ConnectionString + $";Initial Catalog={targetDatabaseName}",
            context.ConnectionString.Current.ProviderName);
    }
}
#endif