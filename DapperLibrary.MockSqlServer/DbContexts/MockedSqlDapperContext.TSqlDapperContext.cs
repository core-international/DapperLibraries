using System;
using System.IO;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using System.Diagnostics;
using DapperLibrary.Helpers;

namespace DapperLibrary.MockSqlServer.DbContexts;

public class MockedSqlDapperContext<TSqlDapperContext>
    where TSqlDapperContext : SqlDapperContext, new()
{
    private bool reuseDb = true;
    
    public string? ReusedFileName { get; internal set; }

    public bool ReuseDb
    {
        get => reuseDb;
        set
        {
            IDapperContext? dapperContext = null;
            if (!value)
            {
                dapperContext = GetInstance();
            }

            reuseDb = value;
            if (dapperContext != null)
            {
                dapperContext.Dispose();
                ReusedFileName = null;
            }
        }
    }

    public bool UseMaster { get; set; } = true;

    public IDapperContext GetInstance(ILogger? logger)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb();
        context.DbPathName = DbPathName;
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public IDapperContext GetInstance(ILogger? logger, string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>(logger).EnsureLocalDb(path);
        context.DbPathName = DbPathName;
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public IDapperContext GetInstance()
    {
        IDapperContext? context;
        string? DbPathName;
        if (!UseMaster)
        {
            if (string.IsNullOrEmpty(ReusedFileName))
            {
                ReusedFileName = GetTempFileNameWithExtension(".mdb");
            }

            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(ReusedFileName);
        }
        else
        {
            (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(null);
        }

        context.DbPathName = DbPathName;
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public IDapperContext GetInstance(string? path)
    {
        var (context, DbPathName) = new LocalDbEnsurerInternal<TSqlDapperContext>().EnsureLocalDb(path);
        context.DbPathName = DbPathName;
        context.DatabaseModel.IdentityInitializer = "IDENTITY(int, 1, 1)";
        context.DatabaseModel.FormatDatetimeAsString =
            dateTime => $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        return context;
    }

    public ContextCreator Use()
    {
        DapperContext.ContextCreator = new ContextCreator(DapperContext.ContextCreator);
        DapperContext.ContextCreator.CreateContext = _ =>
        {
            var dapperContext = GetInstance();
            DapperContext.ContextCreator.RaiseContextCreated(dapperContext);
            return dapperContext;
        };
        return DapperContext.ContextCreator;
    }

    public ContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    private void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHelper((ContextCreator)sender).Value_Disposed;
        }
    }

    private string GetTempFileNameWithExtension(string extension)
    {
        // Get a temporary file name with a unique name and no extension
        var tempFileName = Path.GetTempFileName();

        // Change the extension to '.mdb'
        var tempFileNameWithExtension = Path.ChangeExtension(tempFileName, extension);

        return tempFileNameWithExtension;
    }
}