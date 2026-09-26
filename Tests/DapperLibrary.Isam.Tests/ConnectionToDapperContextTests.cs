using System.Data;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Isam.Tests;

/// <summary>
/// Functional coverage for <see cref="IsamConnectionExtension.ToDapperContext" /> and the explicit cast.
/// </summary>
public class ConnectionToDapperContextTests : IDisposable
{
    private readonly IsamSource _source = new();

    public void Dispose() => _source.Dispose();

    private IsamConnection OpenConnectionHoldingOneNote()
    {
        var connection = _source.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE Notes (Id LONG, Memo TEXT(40))";
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO Notes (Id, Memo) VALUES (1, 'from the caller')";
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
        Assert.Equal("from the caller", notes.Rows[0]["Memo"]);
    }

    [Fact]
    public void ToDapperContext_ByDefault_LeavesTheConnectionOpen()
    {
        using var connection = OpenConnectionHoldingOneNote();

        using (var context = connection.ToDapperContext())
        {
            context.Operations.SetData("INSERT INTO Notes (Id, Memo) VALUES ({0}, {1})", 2, "from the context");
        }

        Assert.Equal(ConnectionState.Open, connection.State);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Memo FROM Notes WHERE Id = 2";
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

        using var context = (IsamDapperContext)connection;

        Assert.Same(connection, context.CreateConnection());
    }
}
