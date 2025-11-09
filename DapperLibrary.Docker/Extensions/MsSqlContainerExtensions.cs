using DapperLibrary.DbContexts;
using System;
using System.IO;
using System.Threading.Tasks;
using DapperLibrary.SqlServer.Extensions;
using Testcontainers.MsSql;

namespace DapperLibrary.Docker;

public static class MsSqlContainerExtensions
{
    public static async Task RestoreDatabaseFromBackupAsync(
        this MsSqlContainer container,
        IDapperContext context,
        string localBackupPath,
        string? targetDatabaseName = null)
    {
        if (targetDatabaseName == null)
        {
            targetDatabaseName = Guid.NewGuid().ToString();
        }

        if (!File.Exists(localBackupPath))
            throw new FileNotFoundException("Backup file not found.", localBackupPath);

        var containerBackupPath = await container.CopyFileIntoContainerUsingDockerCopy(localBackupPath);

        await context.RestoreDatabaseFromBackupAsync(targetDatabaseName, containerBackupPath);
    }
}