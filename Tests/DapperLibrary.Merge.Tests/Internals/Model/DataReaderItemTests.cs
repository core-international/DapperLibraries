using DapperLibrary.Model;
using NSubstitute;
using DbDataReader = System.Data.Common.DbDataReader;

namespace DapperLibrary.Merge.Tests.Model;

public class DataReaderItemTests
{
    private static DbDataReader CreateReaderMock(
        int fieldCount,
        Func<int, string> getName,
        Func<string, object?> getValue)
    {
        var reader = Substitute.For<DbDataReader>();

        reader.FieldCount.Returns(fieldCount);

        reader.GetName(Arg.Any<int>())
            .Returns(ci => getName((int)ci[0]));

        reader[Arg.Any<string>()]
            .Returns(ci => getValue((string)ci[0]));

        return reader;
    }

    [Fact]
    public void Indexer_ReturnsValue_WhenColumnExists()
    {
        var reader = CreateReaderMock(
            fieldCount: 2,
            getName: i => i == 0 ? "Id" : "Name",
            getValue: name => name == "Name" ? "John" : null
        );

        var item = new DataReaderItem(reader);

        var result = item["Name"];

        Assert.Equal("John", result);
    }

    [Fact]
    public void Indexer_PerformsCaseInsensitiveLookup()
    {
        var reader = CreateReaderMock(
            fieldCount: 1,
            getName: i => "USERNAME",
            getValue: name => "Value123"
        );

        var item = new DataReaderItem(reader);

        var result = item["username"];

        Assert.Equal("Value123", result);
    }

    [Fact]
    public void Indexer_ReturnsNull_WhenColumnNotFound()
    {
        var reader = CreateReaderMock(
            fieldCount: 2,
            getName: i => i == 0 ? "A" : "B",
            getValue: name => null
        );

        var item = new DataReaderItem(reader);

        var result = item["Missing"];

        Assert.Null(result);
    }

    [Fact]
    public void Indexer_DoesNotCallReaderIndexer_IfNoMatch()
    {
        var reader = Substitute.For<DbDataReader>();
        reader.FieldCount.Returns(1);
        reader.GetName(0).Returns("DifferentColumn");

        var item = new DataReaderItem(reader);

        var result = item["Wanted"]; // no match

        Assert.Null(result);

        // Verify reader["Wanted"] was NEVER called
        _ = reader.DidNotReceive()[Arg.Any<string>()];
    }

    [Fact]
    public void Indexer_CallsReaderIndexer_ExactlyWhenNamesMatch()
    {
        var reader = Substitute.For<DbDataReader>();
        reader.FieldCount.Returns(3);

        reader.GetName(0).Returns("Id");
        reader.GetName(1).Returns("Value");
        reader.GetName(2).Returns("Other");

        reader["Value"].Returns("Matched!");

        var item = new DataReaderItem(reader);

        var result = item["Value"];

        Assert.Equal("Matched!", result);

        // Verify EXACT column indexer was accessed once
        _ = reader.Received(1)["Value"];
    }
}