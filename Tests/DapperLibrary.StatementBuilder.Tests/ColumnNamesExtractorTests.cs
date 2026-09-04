using DapperLibrary.StatementBuilder.Tests.Helpers;
using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// <see cref="ColumnNamesExtractor"/> is the single place the rest of the builder turns "whatever the
/// caller handed us" into an ordered list of column names, so ordering and independence from the
/// source object are what matter.
/// </summary>
public class ColumnNamesExtractorTests
{
    [Fact]
    public void Instance_IsTheOneSharedExtractor()
    {
        // Arrange, Act, Assert - the type has a private constructor, so the singleton is the only
        // way to reach it and every caller must see the same one.
        Assert.Same(ColumnNamesExtractor.Instance, ColumnNamesExtractor.Instance);
    }

    [Fact]
    public void ExtractDefaultColumnNames_FromADataTable_ReturnsTheColumnsInDeclarationOrder()
    {
        // Arrange
        var table = StatementTestDatabase.OrdersShape();

        // Act
        var columnNames = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(table);

        // Assert
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnNames);
    }

    [Fact]
    public void ExtractDefaultColumnNames_FromADataRow_ReturnsItsTablesColumns()
    {
        // Arrange - a row carries no column list of its own; it answers for the table it belongs to.
        var table = StatementTestDatabase.OrdersShape([1, "Alice", 10]);

        // Act
        var columnNames = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(table.Rows[0]);

        // Assert
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnNames);
    }

    [Fact]
    public void ExtractDefaultColumnNames_FromADataReader_ReturnsTheFieldsInOrder()
    {
        // Arrange
        var table = StatementTestDatabase.OrdersShape([1, "Alice", 10]);
        using var reader = table.CreateDataReader();

        // Act
        var columnNames = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(reader);

        // Assert
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnNames);
    }

    [Fact]
    public void ExtractDefaultColumnNames_FromAnArray_CopiesItInsteadOfHandingBackTheCallersArray()
    {
        // Arrange - the result is stored and later mutated by the statement builders, so it must not
        // alias whatever the caller passed in.
        var source = new[] { "Id", "Customer" };

        // Act
        var columnNames = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(source);

        // Assert
        Assert.Equal(source, columnNames);
        Assert.NotSame(source, columnNames);
    }

    [Fact]
    public void ExtractDefaultColumnNamesAsDuet_FromADataTable_ReturnsOnePairPerColumnWithNoValueYet()
    {
        // Arrange - the "duet" form is the shape the insert builder works in: the name is filled in
        // here and the value is bound later.
        var table = StatementTestDatabase.OrdersShape();

        // Act
        var columnValues = ColumnNamesExtractor.Instance.ExtractDefaultColumnNamesAsDuet(table);

        // Assert
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnValues.Select(pair => pair.Item1));
        Assert.All(columnValues, pair => Assert.Null(pair.Item2));
    }

    [Fact]
    public void ExtractDefaultColumnNamesAsDuet_FromADataRow_ReturnsItsTablesColumns()
    {
        // Arrange
        var table = StatementTestDatabase.OrdersShape([1, "Alice", 10]);

        // Act
        var columnValues = ColumnNamesExtractor.Instance.ExtractDefaultColumnNamesAsDuet(table.Rows[0]);

        // Assert
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnValues.Select(pair => pair.Item1));
    }

    [Fact]
    public void ExtractDefaultColumnNames_FromPairs_CopiesTheArrayAndKeepsEveryPair()
    {
        // Arrange
        var source = new[]
        {
            new WritableTuple<string, object>("Id", 1),
            new WritableTuple<string, object>("Customer", "Alice")
        };

        // Act
        var columnValues = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(source);

        // Assert
        Assert.NotSame(source, columnValues);
        Assert.Equal(new[] { "Id", "Customer" }, columnValues.Select(pair => pair.Item1));
        Assert.Equal(new object[] { 1, "Alice" }, columnValues.Select(pair => pair.Item2));
    }
}
