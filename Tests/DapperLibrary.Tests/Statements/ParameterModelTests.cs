using System.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Tests.Internals;
using DapperLibrary.Tests.TestHelpers;
using Xunit;

namespace DapperLibrary.Tests.Statements;

public class ParameterModelTests
{
    [Fact]
    public void DefaultPrepareCommandParameters_ReplacesPlaceholdersAndCreatesParameters()
    {
        // Arrange
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        var sql = "SELECT {1:out} = {0}";
        object?[] values = { 42 };

        // Act
        var result = model.DefaultPrepareCommandParameters(new TestDatabaseModel
        {
            DumpedCommand = null!,
            BeginDelimiter = null!,
            EndDelimiter = null!,
            EndOfStatement = null!,
            ParameterName = null!,
            Max = null!,
        }, cmd, sql, values);

        // Assert
        Assert.Equal("SELECT @Par1 = @Par0", result);

        var parameters = ((FakeDbParameterCollection)cmd.Parameters).ToList();
        Assert.Equal(2, parameters.Count);

        var p0 = parameters.First(p => p!.ParameterName == "@Par0");
        var p1 = parameters.First(p => p!.ParameterName == "@Par1");

        Assert.Equal(ParameterDirection.Input, p0!.Direction);
        Assert.Equal(42, p0.Value);
        Assert.Equal(ParameterDirection.Output, p1!.Direction);
    }

    [Fact]
    public void DefaultPrepareCommandParameters_HandlesInOutParameters()
    {
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        var sql = "EXEC ProcX {0:inout}";
        object?[] values = { "abc" };

        var result = model.DefaultPrepareCommandParameters(new TestDatabaseModel
        {
            DumpedCommand = null!,
            BeginDelimiter = null!,
            EndDelimiter = null!,
            EndOfStatement = null!,
            ParameterName = null!,
            Max = null!,
        }, cmd, sql, values);

        Assert.Equal("EXEC ProcX @Par0", result);

        var param = ((FakeDbParameterCollection)cmd.Parameters).ToList().Single();
        Assert.Equal(ParameterDirection.InputOutput, param!.Direction);
        Assert.Equal("abc", param.Value);
    }

    [Fact]
    public void DefaultPrepareCommandParameters_DoesNotDuplicateParameters()
    {
        var model = new ParameterModel();
        var cmd = new FakeDbCommand();
        var sql = "SELECT {0}, {0}, {0}";
        object?[] values = { 123 };

        var result = model.DefaultPrepareCommandParameters(new TestDatabaseModel
        {
            DumpedCommand = null!,
            BeginDelimiter = null!,
            EndDelimiter = null!,
            EndOfStatement = null!,
            ParameterName = null!,
            Max = null!,
        }, cmd, sql, values);

        Assert.Equal("SELECT @Par0, @Par0, @Par0", result);
        Assert.Single(((FakeDbParameterCollection)cmd.Parameters).ToList());
    }
}