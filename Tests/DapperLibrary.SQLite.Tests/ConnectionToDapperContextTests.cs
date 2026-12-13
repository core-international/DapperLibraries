using System.Data;
using System.Data.SQLite;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

/// <summary>
/// Functional coverage for <see cref="SQLiteConnectionExtension.ToDapperContext" /> and the explicit
/// cast that calls it.
/// <para>
/// Every test runs against <c>Data Source=:memory:</c>, where each connection gets a private
/// database of its own. That is what makes the assertions conclusive: a context that opened its own
/// connection instead of adopting the caller's would find no tables at all, so seeing the caller's
/// rows proves the connection was really enlisted rather than merely copied by connection string.
/// </para>
/// </summary>
public class ConnectionToDapperContextTests
{
    private static SQLiteConnection OpenConnectionHoldingOneNote()
    {
        var connection = new SQLiteConnection("Data Source=:memory:");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "create table Notes (Id integer primary key, Text text)";
        command.ExecuteNonQuery();
        command.CommandText = "insert into Notes (Id, Text) values (1, 'from the caller')";
        command.ExecuteNonQuery();
        return connection;
    }

    [Fact]
    public void ToDapperContext_ReadsThroughTheConnectionItWasGiven()
    {
        // Arrange
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using var context = connection.ToDapperContext();
        var notes = context?.Operations.GetDataTable("select * from Notes")!;

        // Assert
        Assert.Single(notes.Rows);
        Assert.Equal("from the caller", notes.Rows[0]["Text"]);
    }

    [Fact]
    public void ToDapperContext_HandsBackTheSameConnectionInsteadOfOpeningAnother()
    {
        // Arrange
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using var context = connection.ToDapperContext();

        // Assert
        Assert.Same(connection, context?.CreateConnection());
    }

    [Fact]
    public void ToDapperContext_WritesAreVisibleToTheCallerOnTheSameConnection()
    {
        // Arrange
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using (var context = connection.ToDapperContext())
        {
            context?.Operations.SetData("insert into Notes (Id, Text) values ({0}, {1})", 2, "from the context");
        }

        // Assert - read back with the caller's own command, not through the library.
        using var command = connection.CreateCommand();
        command.CommandText = "select Text from Notes where Id = 2";
        Assert.Equal("from the context", command.ExecuteScalar());
    }

    [Fact]
    public void ToDapperContext_KeepsUsingTheSameConnectionAcrossSeveralOperations()
    {
        // Arrange - the first operation runs a reader, and a reader finishing used to take the
        // connection out of the context's tracking. On a private in-memory database the next
        // operation would then open a connection to an empty database and fail to find the table.
        using var connection = OpenConnectionHoldingOneNote();
        using var context = connection.ToDapperContext();

        // Act
        var first = context?.Operations.GetDataTable("select * from Notes")!;
        context?.Operations.SetData("insert into Notes (Id, Text) values ({0}, {1})", 2, "second");
        var second = context?.Operations.GetDataTable("select * from Notes order by Id")!;

        // Assert
        Assert.Single(first.Rows);
        Assert.Equal(2, second.Rows.Count);
        Assert.Equal("second", second.Rows[1]["Text"]);
        Assert.Same(connection, context?.CreateConnection());
    }

    [Fact]
    public void ToDapperContext_ByDefault_LeavesTheConnectionOpenWhenTheContextIsDisposed()
    {
        // Arrange - the caller created the connection and goes on using it, so the context must not
        // close it out from under them.
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using (var context = connection.ToDapperContext())
        {
            context?.Operations.GetDataTable("select * from Notes");
        }

        // Assert
        Assert.Equal(ConnectionState.Open, connection.State);
        using var command = connection.CreateCommand();
        command.CommandText = "select count(*) from Notes";
        Assert.Equal(1L, command.ExecuteScalar());
    }

    [Fact]
    public void ToDapperContext_WhenItTakesOwnership_ClosesTheConnectionWithTheContext()
    {
        // Arrange
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using (var context = connection.ToDapperContext(ownsConnection: true))
        {
            context?.Operations.GetDataTable("select * from Notes");
        }

        // Assert
        Assert.Equal(ConnectionState.Closed, connection.State);
    }

    [Fact]
    public void ExplicitCast_ProducesAContextOverThatSameConnection()
    {
        // Arrange
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using var context = (SQLiteDapperContext)connection;
        var notes = context.Operations.GetDataTable("select * from Notes")!;

        // Assert
        Assert.Same(connection, context.CreateConnection());
        Assert.Single(notes.Rows);
    }

    [Fact]
    public void ExplicitCast_NeverTakesOwnershipOfTheConnection()
    {
        // Arrange - the cast has nowhere to express ownership, so it uses the non-owning default.
        using var connection = OpenConnectionHoldingOneNote();

        // Act
        using (var context = (SQLiteDapperContext)connection)
        {
            context.Operations.GetDataTable("select * from Notes");
        }

        // Assert
        Assert.Equal(ConnectionState.Open, connection.State);
    }

    [Fact]
    public void ToDapperContext_ForAConnectionThatIsStillClosed_OpensItOnDemand()
    {
        // Arrange - a file database, because a closed :memory: connection has no content to find.
        var databaseFile = Path.Combine(Path.GetTempPath(), $"ToDapperContext{Guid.NewGuid():N}.db");
        try
        {
            using (var seed = new SQLiteConnection($"Data Source={databaseFile}"))
            {
                seed.Open();
                using var command = seed.CreateCommand();
                command.CommandText = "create table Notes (Id integer primary key, Text text)";
                command.ExecuteNonQuery();
            }

            using var connection = new SQLiteConnection($"Data Source={databaseFile}");

            // Act
            using var context = connection.ToDapperContext();
            context?.Operations.SetData("insert into Notes (Id, Text) values ({0}, {1})", 1, "opened later");

            // Assert
            Assert.Equal(ConnectionState.Open, connection.State);
            Assert.Equal(1L, context?.Operations.GetScalar<long>("select count(*) from Notes"));
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try
            {
                if (File.Exists(databaseFile))
                {
                    File.Delete(databaseFile);
                }
            }
            catch (IOException)
            {
                // Scratch space for the test run; leaving it behind is harmless.
            }
        }
    }

    [Fact]
    public void ToDapperContext_ForANullConnection_Throws()
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentNullException>(() => ((SQLiteConnection)null!).ToDapperContext());
    }
}
