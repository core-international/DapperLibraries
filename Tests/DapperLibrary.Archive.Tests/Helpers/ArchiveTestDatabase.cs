using System.Data;
using System.Data.SQLite;
using DapperLibrary.Cache;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.Extensions.Archive.Tests.Helpers;

/// <summary>
/// A private SQLite file and the context that talks to it. The archive library is a thin layer over
/// real DDL and DML, so every test in this project runs against an actual engine: the assertions read
/// back what the database ended up holding rather than what the code claims it did.
/// </summary>
public sealed class ArchiveTestDatabase : IDisposable
{
    public const string ConnectionStringName = "ConnectionString";

    private readonly string _databaseFile =
        Path.Combine(Path.GetTempPath(), $"Archive{Guid.NewGuid():N}.db");

    public ArchiveTestDatabase()
    {
        // The schema caches are process-wide and their "does this table exist" keys are qualified by
        // table name only, not by connection. Every fixture is a brand new database file, so anything
        // still cached from an earlier one is stale by construction and has to go.
        CacheUtility.Instance.Clear();
        Context = new SQLiteDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            $"Data Source={_databaseFile}", typeof(SQLiteParameter).Namespace));
    }

    public SQLiteDapperContext Context { get; }

    public ICustomConnection Connection => Context[ConnectionStringName];

    public void Execute(string sql, params object?[] values)
    {
        Context.Operations.SetData(sql, values);
    }

    public bool TableExists(string tableName)
    {
        return Context.Schema.TableNames.Contains(tableName);
    }

    public long CountRows(string tableName)
    {
        return Context.Operations.GetScalar<long>($"select count(*) from {tableName}");
    }

    /// <summary>
    /// Reads a whole table ordered by its first column, so assertions can compare contents without
    /// depending on the order the engine happens to return rows in.
    /// </summary>
    public DataTable Read(string tableName, string orderByColumn)
    {
        return Context.Operations.GetDataTable($"select * from {tableName} order by {orderByColumn}")!;
    }

    public void Dispose()
    {
        Context.Dispose();
        SQLiteConnection.ClearAllPools();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        try
        {
            if (File.Exists(_databaseFile))
            {
                File.Delete(_databaseFile);
            }
        }
        catch (IOException)
        {
            // The file is only scratch space for the test run; leaving it behind is harmless.
        }
    }
}
