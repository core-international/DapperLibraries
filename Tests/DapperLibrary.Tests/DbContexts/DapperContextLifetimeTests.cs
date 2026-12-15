using System.Data.Common;
using System.Runtime.CompilerServices;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

/// <summary>
/// Regression coverage for the connection and context lifetime defects: connections that were
/// dropped without being closed, contexts that were rooted forever in the factory registry, and a
/// Dispose that was not idempotent.
/// </summary>
[Collection("Non-Parallel Collection")]
public class DapperContextLifetimeTests
{
    [Fact]
    public void Dispose_ClosesConnectionsThatHaveNoDataReader()
    {
        // Arrange - a connection tracked with a null reader is the ordinary case: it is what
        // CreateConnection stores for a plain command. The old Dispose only closed connections
        // that still held a reader, so this one leaked.
        var context = TestDapperContext.GetInstance();
        var connection = Substitute.For<DbConnection>();
        var behavior = ((DapperContext?)context)?.Behavior;
        behavior?.Connections["Default"] =
        [
            new ConnectionWithDataReader(connection, "Data Source=whatever", null)
        ];

        // Act
        context?.Dispose();

        // Assert
        connection.Received(1).Close();
        Assert.Empty(behavior?.Connections ?? []);
    }

    [Fact]
    public void Dispose_DisposesTheTrackedConnection()
    {
        // Arrange
        var context = TestDapperContext.GetInstance();
        var connection = Substitute.For<DbConnection>();
        ((DapperContext?)context)?.Behavior.Connections["Default"] =
        [
            new ConnectionWithDataReader(connection, "Data Source=whatever", null)
        ];

        // Act
        context?.Dispose();

        // Assert - Close returns the connection to the pool, Dispose releases the provider state.
        connection.Received().Dispose();
    }

    [Fact]
    public void Dispose_IsIdempotent()
    {
        // Arrange
        var context = TestDapperContext.GetInstance();
        var connection = Substitute.For<DbConnection>();
        ((DapperContext?)context)?.Behavior.Connections["Default"] =
        [
            new ConnectionWithDataReader(connection, "Data Source=whatever", null)
        ];
        var disposedRaised = 0;
        ((DapperContext?)context)?.Disposed += (_, _) => disposedRaised++;

        // Act
        context?.Dispose();
        context?.Dispose();

        // Assert - the second call is a no-op rather than a second teardown.
        Assert.Equal(1, disposedRaised);
        connection.Received(1).Close();
    }

    [Fact]
    public void Dispose_RemovesTheContextFromTheFactoryRegistry()
    {
        // Arrange
        var context = TestDapperContext.GetInstance();
        Assert.Contains(context, DapperContextFactory.Instance.DapperContexts);

        // Act
        context?.Dispose();

        // Assert
        Assert.DoesNotContain(context, DapperContextFactory.Instance.DapperContexts);
    }

    [Fact]
    public void FactoryRegistry_DoesNotKeepUndisposedContextsAlive()
    {
        // Arrange - a context that the caller forgets to dispose used to stay reachable from the
        // static registry forever, so it could never be collected and its finalizer never ran.
        DapperContextFactory.Instance.DapperContexts.Clear();
        var countBefore = DapperContextFactory.Instance.DapperContexts.Count;
        CreateAndAbandonContext();

        // Act
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert - the entry is pruned once the target has been collected.
        Assert.Equal(countBefore, DapperContextFactory.Instance.DapperContexts.Count);
    }

    // Kept out of the caller so the local does not stay rooted on the stack frame under test.
    // A plain context, not TestDapperContext.GetInstance(): MockSqlServer contexts are also held
    // by the factory's connection-string patching map until disposed, which would mask the registry.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateAndAbandonContext()
    {
        _ = new SqlDapperContext();
    }

    [Fact]
    public void Schema_IsCachedAcrossAccesses()
    {
        // Arrange - Schema used to allocate a new DatabaseSchema on every property read.
        using var context = TestDapperContext.GetInstance();

        // Act
        var first = context?.Schema;
        var second = context?.Schema;

        // Assert
        Assert.Same(first, second);
    }

    [Fact]
    public void Indexer_ReturnsTheSameCustomConnectionForTheSameName()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();

        // Act
        var first = context?["Reporting"];
        var second = context?["Reporting"];

        // Assert
        Assert.Same(first, second);
    }
}
