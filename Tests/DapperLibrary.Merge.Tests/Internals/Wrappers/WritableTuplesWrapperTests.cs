using System.Data;
using System.Data.Common;
using DapperLibrary.Data.Wrappers;

namespace DapperLibrary.Merge.Tests.Wrappers;

public class WritableTuplesWrapperTests
{
    [Fact]
    public void Constructor_PopulatesDataTable_SetsTableName_And_ColumnTypes()
    {
        // Arrange
        var rows = new[]
        {
            new[]
            {
                new KeyValuePair<string, object>("Id", 1),
                new KeyValuePair<string, object>("Score", 12.5)
            },
            new[]
            {
                new KeyValuePair<string, object>("Id", 2),
                new KeyValuePair<string, object>("Score", 7.75)
            }
        };

        // Act
        var wrapper = new WritableTuplesWrapper(rows, "Results");

        // Assert
        Assert.NotNull(wrapper.DataTable);
        Assert.Equal("Results", wrapper.TableName);
        Assert.Equal(2, wrapper.DataTable!.Rows.Count);
        Assert.Equal(2, wrapper.DataTable.Columns.Count);

        // Column names
        Assert.Equal("Id", wrapper.DataTable.Columns[0].ColumnName);
        Assert.Equal("Score", wrapper.DataTable.Columns[1].ColumnName);

        // Column data types inferred from first row values
        Assert.Equal(typeof(int), wrapper.DataTable.Columns["Id"]!.DataType);
        Assert.Equal(typeof(double), wrapper.DataTable.Columns["Score"]!.DataType);

        // Values
        Assert.Equal(1, wrapper.DataTable.Rows[0]["Id"]);
        Assert.Equal(7.75, wrapper.DataTable.Rows[1]["Score"]);
    }

    [Fact]
    public void ImplicitConversion_ToDataTable_ReturnsUnderlyingInstance()
    {
        // Arrange
        var rows = new[]
        {
            new[] { new KeyValuePair<string, object>("A", 10) }
        };
        var wrapper = new WritableTuplesWrapper(rows, "T");

        // Act
        DataTable? dt = wrapper; // implicit conversion

        // Assert
        Assert.Same(wrapper.DataTable, dt);
        Assert.Equal(1, dt!.Rows.Count);
        Assert.Equal(10, dt.Rows[0]["A"]);
    }

    [Fact]
    public void ImplicitConversion_ToDbDataReader_AllowsReadingData()
    {
        // Arrange
        var rows = new[]
        {
            new[]
            {
                new KeyValuePair<string, object>("Id", 7),
                new KeyValuePair<string, object>("Tag", "x")
            }
        };
        var wrapper = new WritableTuplesWrapper(rows, "Tags");

        // Act / Assert
        using DbDataReader reader = wrapper; // implicit conversion
        Assert.Equal(2, reader.FieldCount);
        Assert.True(reader.Read());
        Assert.Equal(7, reader.GetInt32(0));
        Assert.Equal("x", reader.GetString(1));
        Assert.False(reader.Read());
    }

    [Fact]
    public void Constructor_WithEmptyArray_CreatesEmptyDataTable_WithGivenTableName()
    {
        // Arrange
        var empty = new KeyValuePair<string, object>[][] { };

        // Act
        var wrapper = new WritableTuplesWrapper(empty, "EmptyTable");

        // Assert
        Assert.NotNull(wrapper.DataTable);
        Assert.Equal("EmptyTable", wrapper.TableName);
        Assert.Empty(wrapper.DataTable!.Columns);
        Assert.Equal(0, wrapper.DataTable.Rows.Count);
    }
}