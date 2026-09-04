using DapperLibrary.StatementBuilder.Tests.Helpers;
using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// <see cref="StatementBuilderExtensions"/> is how a context hands out the four builders. The
/// column-name extractor is stateless and shared; the other three carry the context whose dialect
/// they generate for, so each caller gets its own.
/// </summary>
[Collection("Non-Parallel Collection")]
public class StatementBuilderExtensionsTests
{
    [Fact]
    public void GetColumnNamesExtractor_ReturnsTheSharedExtractor()
    {
        // Arrange
        using var db = new StatementTestDatabase();

        // Act
        var extractor = db.Context.GetColumnNamesExtractor();

        // Assert
        Assert.Same(ColumnNamesExtractor.Instance, extractor);
    }

    [Fact]
    public void GetCreateStatementHelper_ReturnsAHelperBoundToTheContext()
    {
        // Arrange
        using var db = new StatementTestDatabase();

        // Act
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Assert - the delimiters in the statement come from the context's database model, which is
        // what "bound to the context" has to mean.
        Assert.IsType<CreateStatementHelper>(helper);
        Assert.Contains("\"Orders\"", helper.CreateSelectStatement("Orders", Array.Empty<string>(), ref offset));
    }

    [Fact]
    public void GetMergeCommandBuilder_ReturnsAFreshBuilderEachTime()
    {
        // Arrange
        using var db = new StatementTestDatabase();

        // Act
        var first = db.Context.GetMergeCommandBuilder();
        var second = db.Context.GetMergeCommandBuilder();

        // Assert
        Assert.IsType<MergeCommandBuilder>(first);
        Assert.NotSame(first, second);
    }

    [Fact]
    public void GetParameterBuilder_ReturnsAFreshBuilderEachTime()
    {
        // Arrange
        using var db = new StatementTestDatabase();

        // Act
        var first = db.Context.GetParameterBuilder();
        var second = db.Context.GetParameterBuilder();

        // Assert
        Assert.IsType<ParameterBuilder>(first);
        Assert.NotSame(first, second);
    }
}
