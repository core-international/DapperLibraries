using DapperLibrary.DbContexts;
using DapperLibrary.Installation;
using DapperLibrary.MockSqlServer.Interfaces;
using DapperLibrary.MockSqlServer.Interfaces.SqlServer;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using DapperLibrary.Factory;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.SqlServer;

internal class LocalDbEnsurerInternal<TSqlDapperContext> : ILocalDbEnsurer
    where TSqlDapperContext : IDapperContext, new()
{
    public Func<IDetachDatabase> GetLocalDb { get; set; }
    public IInstallationEnsurer installationEnsurer { get; set; }
    public string? DbPathName { get; internal set; }

    public LocalDbEnsurerInternal(ILogger? logger)
    {
        var loggerInstance = logger ?? LoggerFactoryContainer.Instance.LoggerFactory.GetLogger();
        ConnectionString = "Server=(LocalDB)\\MSSQLLocalDB;Integrated Security=true;";
        installationEnsurer = InstallationEnsurer.GetInstance(loggerInstance);
        GetLocalDb = () => LocalDbInternal<TSqlDapperContext>.GetInstance(loggerInstance);
    }

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(bool useDocker)
    {
        return EnsureLocalDb(null, useDocker);
    }

    public string ConnectionString { get; set; }

    public string SetConnectionString(string? databasePath)
    {
        ConnectionString =
            $"Server=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={databasePath};Integrated Security=True;";
        return ConnectionString;
    }

    public event EventHandler? Disposed;

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(string? databasePath, bool useDocker)
    {
        var downloader = FileDownloader;
        const string path = "https://download.microsoft.com/download/7/c/1/" +
                            "7c14e92e-bdcb-4f89-b7cf-93543e7112d1/SqlLocalDB.msi";
        if (!installationEnsurer.EnsureIsInstalled(downloader,
                path, useDocker,
                GetKeywords()))
        {
            return (null, null);
        }
        string connectionString;
        if (string.IsNullOrEmpty(databasePath))
        {
            connectionString = ConnectionString;
        }
        else
        {
            connectionString = SetConnectionString(databasePath);
            DbPathName = databasePath;
            ((ILocalDb)GetLocalDb()).CreateDatabase(DbPathName, useDocker);
        }

        var dataBase = new TSqlDapperContext();
        ((DapperContext)(IDapperContext)dataBase).AlternativeConnectionString = connectionString;
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).AddConnectionStringPatching(connectionString, dataBase, DbPathName, GetLocalDb);
        if (!string.IsNullOrEmpty(databasePath))
        {
            dataBase.Disposed += (s, e) =>
                                    {
                                        GetLocalDb().DetachDatabase(
                                            Path.GetFileNameWithoutExtension(DbPathName)!, DbPathName, useDocker);
                                        Disposed?.Invoke(s, e);
                                    };
        }
        return (dataBase, DbPathName);
    }

    public IFileDownloader FileDownloader
    {
        get;
        set;
    } = DapperLibrary.FileDownloader.Instance;

    private static string[] GetKeywords()
    {
        var sqlServer = "SQL Server";
        var localdb = "LocalDB";
        var keywords = new[] { sqlServer, localdb };
        return keywords;
    }

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime,
        bool useDocker,
        out string? databasePath)
    {
        return EnsureLocalDb(dateTime, "ConnectionString", useDocker, out databasePath);
    }

    private string? Resolve(string filename)
    {
        return Environment
            .GetEnvironmentVariable("PATH")?
            .Split(';')
            .FirstOrDefault(p => File.Exists(Path.Combine(p, filename)));
    }
    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime,
        string databasePrefix, bool useDocker, out string? databasePath)
    {
        var resolveExeUsingPath =
            Resolve("sqllocaldb.exe");
        var start = new ProcessStartInfo
        {
            FileName = resolveExeUsingPath!,
            WindowStyle = ProcessWindowStyle.Hidden,
            CreateNoWindow = true,
            Arguments = "stop MSSQLLocalDB"
        };
        Process.Start(start)?.WaitForExit();
        start.Arguments = "delete MSSQLLocalDB";
        Process.Start(start)?.WaitForExit();
        start.Arguments = "create MSSQLLocalDB";
        Process.Start(start)?.WaitForExit();
        var saveDirectory = Environment.GetEnvironmentVariable("TEMP") ?? Environment.CurrentDirectory;
        databasePath = Path.Combine(saveDirectory,
            $"{databasePrefix}_{dateTime:yyyyMMdd_hhmmss}.mdf");
        if (!((ILocalDb)GetLocalDb()).AttachExistingDb && File.Exists(databasePath))
        {
            File.Delete(databasePath);
        }

        var changeExtension = databasePath.Replace(".mdf", "_log.ldf");
        if (!((ILocalDb)GetLocalDb()).AttachExistingDb && File.Exists(changeExtension))
        {
            File.Delete(changeExtension);
        }

        return EnsureLocalDb(databasePath, useDocker);
    }
}