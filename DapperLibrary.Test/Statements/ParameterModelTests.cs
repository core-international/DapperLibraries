using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Test.Internals;
using DapperLibrary.Test.TestHelpers;
using Xunit;

namespace DapperLibrary.Test.Statements;

public class ParameterModelTests
{
    [Fact]
    public void DefaultPrepareCommandParameters_ReplacesPlaceholdersAndCreatesParameters()
    {
        // Arrange
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        string sql = "SELECT {1:out} = {0}";
        object?[] values = { 42 };

        // Act
        string result = model.DefaultPrepareCommandParameters(new TestDatabaseModel(), cmd, sql, values);

        // Assert
        Assert.Equal("SELECT @Par1 = @Par0", result);

        var parameters = ((FakeDbParameterCollection)cmd.Parameters).ToList();
        Assert.Equal(2, parameters.Count);

        var p0 = parameters.First(p => p.ParameterName == "@Par0");
        var p1 = parameters.First(p => p.ParameterName == "@Par1");

        Assert.Equal(ParameterDirection.Input, p0.Direction);
        Assert.Equal(42, p0.Value);
        Assert.Equal(ParameterDirection.Output, p1.Direction);
    }

    [Fact]
    public void DefaultPrepareCommandParameters_HandlesInOutParameters()
    {
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        string sql = "EXEC ProcX {0:inout}";
        object?[] values = { "abc" };

        string result = model.DefaultPrepareCommandParameters(new TestDatabaseModel(), cmd, sql, values);

        Assert.Equal("EXEC ProcX @Par0", result);

        var param = ((FakeDbParameterCollection)cmd.Parameters).ToList().Single();
        Assert.Equal(ParameterDirection.InputOutput, param.Direction);
        Assert.Equal("abc", param.Value);
    }

    [Fact]
    public void DefaultPrepareCommandParameters_DoesNotDuplicateParameters()
    {
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        string sql = "SELECT {0}, {0}, {0}";
        object?[] values = { 123 };

        string result = model.DefaultPrepareCommandParameters(new TestDatabaseModel(), cmd, sql, values);

        Assert.Equal("SELECT @Par0, @Par0, @Par0", result);
        Assert.Single(((FakeDbParameterCollection)cmd.Parameters).ToList());
    }
}