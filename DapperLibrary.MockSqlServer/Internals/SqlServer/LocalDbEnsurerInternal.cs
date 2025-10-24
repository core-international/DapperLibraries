using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Installation;
using DapperLibrary.MockSqlServer.Interfaces.SqlServer;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.SqlServer;

internal class LocalDbEnsurerInternal<TSqlDapperContext> : ILocalDbEnsurer
    where TSqlDapperContext : IDapperContext, new()
{
    public Func<ILocalDb> GetLocalDb { get; set; }
    public IInstallationEnsurer installationEnsurer { get; set; }
    public string? DbPathName { get; internal set; }

    public LocalDbEnsurerInternal(ILogger? logger = null)
    {
        var loggerInstance = logger ?? LoggerFactoryContainer.Instance.LoggerFactory.GetLogger();
        ConnectionString = "Server=(LocalDB)\\MSSQLLocalDB;Integrated Security=true;";
        installationEnsurer = InstallationEnsurer.GetInstance(loggerInstance);
        GetLocalDb = () => LocalDbInternal<TSqlDapperContext>.GetInstance(loggerInstance);
    }

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb()
    {
        return EnsureLocalDb(null);
    }

    public string ConnectionString { get; set; }

    public string SetConnectionString(string? databasePath)
    {
        ConnectionString =
            $"Server=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={databasePath};Integrated Security=True;";
        return ConnectionString;
    }

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(string? databasePath)
    {
        var downloader = FileDownloader;
        if (!installationEnsurer.EnsureIsInstalled(downloader,
                "https://download.microsoft.com/download/7/c/1/7c14e92e-bdcb-4f89-b7cf-93543e7112d1/SqlLocalDB.msi",
                GetKeywords()))
        {
            return (null, null);
        }
        string connectionStringSettings;
        if (string.IsNullOrEmpty(databasePath))
        {
            connectionStringSettings = ConnectionString;
        }
        else
        {
            connectionStringSettings = SetConnectionString(databasePath);
            DbPathName = databasePath;
            GetLocalDb().CreateDatabase(DbPathName);
        }

        var dataBase = new TSqlDapperContext();
        dataBase.PatchConnectionString += (_, e) =>
        {
            e.ConnectionString = connectionStringSettings;
        };
        dataBase.Disposed += (_, _) =>
        {
            var dbPathName = DbPathName ?? dataBase.DbPathName;
            if (!string.IsNullOrEmpty(dbPathName))
            {
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(dbPathName);
                GetLocalDb().DetachDatabase(fileNameWithoutExtension!, dbPathName);
            }
        };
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

    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime, out string? databasePath)
    {
        return EnsureLocalDb(dateTime, "LocalDb", out databasePath);
    }

    private string? Resolve(string filename)
    {
        return Environment
            .GetEnvironmentVariable("PATH")?
            .Split(';')
            .FirstOrDefault(p => File.Exists(Path.Combine(p, filename)));
    }
    public (IDapperContext? Context, string? DbPathName) EnsureLocalDb(DateTime dateTime, string databasePrefix,
        out string? databasePath)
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
        if (!GetLocalDb().AttachExistingDb && File.Exists(databasePath))
        {
            File.Delete(databasePath);
        }

        var changeExtension = databasePath.Replace(".mdf", "_log.ldf");
        if (!GetLocalDb().AttachExistingDb && File.Exists(changeExtension))
        {
            File.Delete(changeExtension);
        }

        return EnsureLocalDb(databasePath);
    }
}