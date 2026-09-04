#if NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
#if NET6_0_OR_GREATER
using DapperLibrary.Logging;
#endif
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.MockSqlServer.Interfaces;
using ILogger = System.Diagnostics.ILogger;

namespace DapperLibrary.MockSqlServer.SqlServer;

internal class LocalDbInternal<TSqlDapperContext> : ILocalDb
    where TSqlDapperContext : IDapperContext, new()
{
    private readonly ILogger? _logger;
    private ILocalDb? _dbInternal;
    private bool isDisposed;

    public static LocalDbInternal<TSqlDapperContext> Instance { get; } = new(
#if NET6_0_OR_GREATER
            new DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())
#else
            null
#endif
        );

    public LocalDbInternal(ILogger? logger)
    {
        _logger = logger;
        AttachExistingDb = true;
    }

    ~LocalDbInternal()
    {
        if (!isDisposed)
        {
            Disposed?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? Disposed;

    public bool CreateDatabase(string? dbFileName, bool useDocker)
    {
        return CreateDatabase(Path.GetFileNameWithoutExtension(dbFileName)!, dbFileName, useDocker);
    }

    public bool CreateDatabase(string dbName, string? dbFileName, bool useDocker)
    {
        try
        {
            var (context, DbFileName) = 
                new LocalDbEnsurerInternal<TSqlDapperContext>(_logger).EnsureLocalDb(useDocker);
            if (context != null)
            {
                context.Disposed += (s, e) =>
                {
                    Disposed?.Invoke(this, EventArgs.Empty);
                    isDisposed = true;
                };
                ((DapperContext)context).DbPathName = DbFileName;
                using (context)
                {
                    if (File.Exists(dbFileName))
                    {
                        if (AttachExistingDb)
                        {
                            context.Operations.SetData(
                                $@"if(select count(1) from sys.sysdatabases where name='{dbName
                                    }')=0 CREATE DATABASE {context.DatabaseModel.EncloseInIdentifiers(dbName)
                                    } ON ( FILENAME = N'{dbFileName}' ) FOR ATTACH");
                            return true;
                        }

                        if (!MockedSqlDapperContext.ReuseDb || 
                            dbFileName != MockedSqlDapperContext.ReusedFileName)
                        {
                            DropDatabase(dbName, dbFileName, useDocker);

                            MockedSqlDapperContext.ReusedFileName = null;
                        }
                    }

                    try
                    {
                        if (!File.Exists(dbFileName))
                        {
                            context.Operations.SetData(
                                $"if(select count(1) from master.sys.sysdatabases where name='{
                                        dbName}')>0 EXEC master.dbo.sp_detach_db @dbname = N'{dbName}'");
                        }

                        context.Operations.SetData(
                            $"if(select count(1) from sys.sysdatabases where name='{
                                dbName}')>0 DROP DATABASE IF EXISTS {context.DatabaseModel.EncloseInIdentifiers(dbName)}");
                    }
                    catch (Exception e)
                    {
                        _logger?.Log(DiagnosticLevel.Error, e, "Error in CreateDatabase",
                            Application.Instance.ProductName);
                        try
                        {
                            context.Operations.SetData(
                                $"if(select count(1) from master.sys.sysdatabases where name='{
                                    dbName}')>0 EXEC master.dbo.sp_detach_db @dbname = N'{dbName}'");
                        }
                        catch (Exception exception)
                        {
                            _logger?.Log(DiagnosticLevel.Error, exception, "Error in CreateDatabase",
                                Application.Instance.ProductName);
                        }
                    }

                    if (File.Exists(dbFileName) && dbFileName != null)
                    {
                        File.Delete(dbFileName);
                    }

                    var changeExtension = dbFileName?.Substring(0, dbFileName.Length - 4) + "_log.ldf";
                    if (File.Exists(changeExtension))
                    {
                        File.Delete(changeExtension);
                    }

                    context.Operations.SetData(string.Format(
                        "CREATE DATABASE {0} ON (NAME = N'{2}', FILENAME = '{1}')",
                        context.DatabaseModel.EncloseInIdentifiers(dbName),
                        dbFileName, dbName));
                }
            }

            if (File.Exists(dbFileName))
            {
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger?.Log(DiagnosticLevel.Error, ex, "Error creating database", null);
            return false;
        }
    }

    public void DropDatabase(string dbName, bool useDocker)
    {
        DropDatabase(dbName, null, useDocker);
    }

    private void DropDatabase(string dbName, string? dbFileName, bool useDocker)
    {
        if (string.IsNullOrEmpty(dbFileName))
        {
            var (localDb, DbFileName) = new LocalDbEnsurerInternal<TSqlDapperContext>(_logger).EnsureLocalDb(useDocker);
            ((DapperContext?)localDb)?.DbPathName = DbFileName;
            dbFileName = DbFileName;
            if (string.IsNullOrEmpty(dbFileName))
            {
                dbFileName=localDb?.Operations.GetScalar<string>(
                    "SELECT physical_name AS FilePath FROM sys.master_files WHERE " +
                    "DB_NAME(database_id) = {0}", dbName);
            }
            localDb?.Dispose();
        }
        if (DetachDatabase(dbName, dbFileName, useDocker) && dbFileName != null)
        {
            File.Delete(dbFileName);
            if (File.Exists(Path.ChangeExtension(dbFileName, ".ldf")))
            {
                File.Delete(Path.ChangeExtension(dbFileName, ".ldf"));
            }
        }
    }

    public bool AttachExistingDb { get; set; }

    public bool DetachDatabase(string dbName, string? path, bool useDocker)
    {
        try
        {
            var (localDb, DbFileName) = new LocalDbEnsurerInternal<TSqlDapperContext>(_logger
                ).EnsureLocalDb(useDocker);
            if (localDb != null)
            {
                ((DapperContext)localDb).DbPathName = DbFileName;
                using (localDb)
                {
                    try
                    {
                        localDb.Operations.SetData(
                            $"alter database {localDb.DatabaseModel.EncloseInIdentifiers(dbName)
                                } set single_user with rollback immediate");
                        localDb.Operations.SetData($"exec sp_detach_db '{dbName}'");
                    }
                    catch (Exception e)
                    {
                        _logger?.Log(DiagnosticLevel.Error, e, "Error detaching database", null);
                    }

                    if (path == null || !File.Exists(path))
                    {
                        return true;
                    }

                    if (!MockedSqlDapperContext.ReuseDb || path != MockedSqlDapperContext.ReusedFileName)
                    {
                        File.Delete(path);
                        if (File.Exists(Path.ChangeExtension(path, ".ldf")))
                        {
                            File.Delete(Path.ChangeExtension(path, ".ldf"));
                        }
                    }

                    return true;
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger?.Log(DiagnosticLevel.Error, ex, "Error detaching database", null);
            return false;
        }
    }

    public SqlConnection? GetLocalDb(string dbName, string dbFolder, bool useDocker, bool deleteIfExists = false)
    {
        try
        {
            var mdfFilename = dbName + ".mdf";
            var dbFileName = Path.Combine(dbFolder, mdfFilename);
            var logFileName = Path.Combine(dbFolder, $"{dbName}_log.ldf");
            if (!Directory.Exists(dbFolder))
            {
                Directory.CreateDirectory(dbFolder);
            }

            if (File.Exists(dbFileName) && deleteIfExists)
            {
                if (File.Exists(logFileName))
                {
                    File.Delete(logFileName);
                }

                File.Delete(dbFileName);
                CreateDatabase(dbName, dbFileName, useDocker);
            }
            else if (!File.Exists(dbFileName))
            {
                CreateDatabase(dbName, dbFileName, useDocker);
            }

            var connectionString =
                string.Format(
                    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDBFileName={1};"+
                    "Initial Catalog={0};Integrated Security=True;",
                    dbName, dbFileName);
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }
        catch (Exception ex)
        {
            _logger?.Log(DiagnosticLevel.Error, ex, "Error in getting local db", null);
            return null;
        }
    }

    public static ILocalDb GetInstance(ILogger? logger)
    {
        return Instance.GetInstanceNonStatic(logger);
    }

    public virtual ILocalDb GetInstanceNonStatic(ILogger? logger)
    {
        return Instance._dbInternal ??= new LocalDbInternal<TSqlDapperContext>(logger);
    }
}