using System.Data;
using DapperLibrary.Access.DbContexts;
using Access.Data.AccessClient;
using Xunit;

namespace DapperLibrary.Access.Tests;

/// <summary>
/// Functional coverage for <see cref="AccessConnectionExtension.ToDapperContext" /> and the explicit cast.
/// </summary>
public class ConnectionToDapperContextTests : IDisposable
{
    private readonly AccessDatabaseFile _database = new();

    public void Dispose() => _database.Dispose();

    private AccessConnection OpenConnectionHoldingOneNote()
    {
        var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE Notes (Id INTEGER PRIMARY KEY, [Text] VARCHAR(40))";
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO Notes (Id, [Text]) VALUES (1, 'from the caller')";
        command.ExecuteNonQuery();
        return connection;
    }

    [Fact]
    public void ToDapperContext_WorksThroughTheCallersConnection()
    {
        using var connection = OpenConnectionHoldingOneNote();

        using var context = connection.ToDapperContext();
        var notes = context.Operations.GetDataTable("SELECT * FROM Notes")!;

        Assert.Same(connection, context.CreateConnection());
        Assert.Single(notes.Rows);
        Assert.Equal("from the caller", notes.Rows[0]["Text"]);
    }

    [Fact]
    public void ToDapperContext_ByDefault_LeavesTheConnectionOpen()
    {
        using var connection = OpenConnectionHoldingOneNote();

        using (var context = connection.ToDapperContext())
        {
            context.Operations.SetData("INSERT INTO Notes (Id, [Text]) VALUES ({0}, {1})", 2, "from the context");
        }

        Assert.Equal(ConnectionState.Open, connection.State);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT [Text] FROM Notes WHERE Id = 2";
        Assert.Equal("from the context", command.ExecuteScalar());
    }

    [Fact]
    public void ToDapperContext_WhenItOwnsTheConnection_ClosesItWithTheContext()
    {
        var connection = OpenConnectionHoldingOneNote();

        using (var context = connection.ToDapperContext(ownsConnection: true))
        {
            context.Operations.GetDataTable("SELECT * FROM Notes");
        }

        Assert.Equal(ConnectionState.Closed, connection.State);
    }

    [Fact]
    public void ExplicitCast_BuildsAContextOverTheConnection()
    {
        using var connection = OpenConnectionHoldingOneNote();

        using var context = (AccessDapperContext)connection;

        Assert.Same(connection, context.CreateConnection());
    }
}
