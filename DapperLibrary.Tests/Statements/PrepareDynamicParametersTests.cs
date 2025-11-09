using DapperLibrary.DbContexts.Model;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Statements;

[Collection("Non-Parallel Collection")]
public class PrepareDynamicParametersTests
{
    [Fact]
    public void PrepareDynamicParameters_ReplacesPlaceholdersAndCreatesParameters()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };
        var sql = "SELECT {1:out} = {0}";
        object?[] values = { 42,0 };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (resultSql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext,sql, values);

        // Assert
        Assert.Equal("SELECT @Par1 = @Par0", resultSql);

        var names = parameters.ParameterNames.ToList();
        Assert.Contains("Par0", names);
        Assert.Contains("Par1", names);

        var p0 = parameters.Get<dynamic>("@Par0");
        Assert.Equal(42, p0);

        var outParam = parameters.ParameterNames
            .Select(name => parameters)
            .FirstOrDefault(); // Output value can't be directly retrieved before execution
    }

    [Fact]
    public void PrepareDynamicParameters_HandlesInOutParameter()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };
        var sql = "EXEC ProcX {0:inout}";
        object?[] values = { "abc" };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (resultSql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext, sql, values);

        // Assert
        Assert.Equal("EXEC ProcX @Par0", resultSql);
        Assert.Contains("Par0", parameters.ParameterNames);

        // Check direction indirectly: we can’t read Direction from Dapper directly,
        // but we can ensure the placeholder replaced correctly and value assigned
        var value = parameters.Get<dynamic>("@Par0");
        Assert.Equal("abc", value);
    }

    [Fact]
    public void PrepareDynamicParameters_DoesNotDuplicateParameters()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };
        var sql = "SELECT {0}, {0}, {0}";
        object?[] values = { 123 };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (resultSql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext, sql, values);

        // Assert
        Assert.Equal("SELECT @Par0, @Par0, @Par0", resultSql);
        Assert.Single(parameters.ParameterNames);
        Assert.Equal(123, parameters.Get<dynamic>("@Par0"));
    }

    [Fact]
    public void PrepareDynamicParameters_HandlesNullValues()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };
        var sql = "INSERT INTO TableX VALUES ({0}, {1})";
        object?[] values = { null, "test" };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (resultSql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext, sql, values);

        // Assert
        Assert.Equal("INSERT INTO TableX VALUES (@Par0, @Par1)", resultSql);
        Assert.Equal(null, parameters.Get<dynamic>("@Par0"));
        Assert.Equal("test", parameters.Get<dynamic>("@Par1"));
    }

    [Fact]
    public void PrepareDynamicParameters_HandlesOutputOnlyParameter()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };
        var sql = "EXEC ProcY {0:out}";
        object?[] values = { null };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (resultSql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext, sql, values);

        // Assert
        Assert.Equal("EXEC ProcY @Par0", resultSql);
        Assert.Contains("Par0", parameters.ParameterNames);
    }

    [Fact]
    public void PrepareDynamicParameters_ReturnsEmptyIfCommandTextNull()
    {
        // Arrange
        var model = new ParameterModel { ParameterPrefix = "@" };

        // Act
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var (sql, parameters, _, _) = model.PrepareDynamicParameters(dapperContext, null);

        // Assert
        Assert.Equal(string.Empty, sql);
        Assert.Empty(parameters.ParameterNames);
    }
}