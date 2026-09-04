using System.Data;
using System.Data.SQLite;
using DapperLibrary.Cache;
using DapperLibrary.Configuration;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.StatementBuilder.Tests.Helpers;

/// <summary>
/// A private SQLite file with an <c>Orders</c> table, plus the context the statement builder reads
/// its dialect from. The statements the builder produces carry positional placeholders, so a test
/// can hand them straight back to the context and let a real engine decide whether they are correct.
/// </summary>
public sealed class StatementTestDatabase : IDisposable
{
    public const string ConnectionStringName = "ConnectionString";

    private readonly string _databaseFile =
        Path.Combine(Path.GetTempPath(), $"StatementBuilder{Guid.NewGuid():N}.db");

    public StatementTestDatabase()
    {
        // The schema caches are process-wide and their "does this table exist" keys are qualified by
        // table name only, not by connection. Every fixture is a brand new database file, so anything
        // still cached from an earlier one is stale by construction and has to go.
        CacheUtility.Instance.Clear();
        Context = new SQLiteDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            $"Data Source={_databaseFile}", typeof(SQLiteParameter).Namespace));
        Context.Operations.SetData(
            "create table Orders (Id integer not null, Customer text, Total integer, primary key (Id))");
        Context.Operations.SetData("insert into Orders (Id, Customer, Total) values (1, 'Alice', 10)");
        Context.Operations.SetData("insert into Orders (Id, Customer, Total) values (2, 'Bob', 20)");
        Context.Operations.SetData("insert into Orders (Id, Customer, Total) values (3, 'Carol', 30)");
    }

    public SQLiteDapperContext Context { get; }

    /// <summary>
    /// Runs a generated statement, feeding the values into its <c>{n}</c> placeholders.
    /// </summary>
    public int Execute(string sql, params object?[] values)
    {
        return Context.Operations.SetData(sql, values);
    }

    /// <summary>
    /// Runs a generated query, feeding the values into its <c>{n}</c> placeholders.
    /// </summary>
    public DataTable Query(string sql, params object?[] values)
    {
        return Context.Operations.GetDataTable(sql, values)!;
    }

    public DataTable ReadOrders()
    {
        return Context.Operations.GetDataTable("select * from Orders order by Id")!;
    }

    public long CountOrders()
    {
        return Context.Operations.GetScalar<long>("select count(*) from Orders");
    }

    /// <summary>
    /// A detached <see cref="DataTable"/> with the same shape as the <c>Orders</c> table, for the
    /// builder overloads that take a <see cref="DataRow"/> or a <c>DbDataReader</c>.
    /// </summary>
    public static DataTable OrdersShape(params object[][] rows)
    {
        var table = new DataTable("Orders");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Customer", typeof(string));
        table.Columns.Add("Total", typeof(int));
        table.PrimaryKey = new[] { table.Columns["Id"]! };
        foreach (var row in rows)
        {
            table.Rows.Add(row);
        }

        return table;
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
