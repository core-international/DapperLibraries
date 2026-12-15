using System.Data;
using DapperLibrary.Tables;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.

namespace DapperLibrary.Tests.Extensions.Data;

public class DataTableJsonExtensionTests
{
    [Fact]
    public void Sort_ByOneColumn_Ascending()
    {
        // Arrange
        var table = CreateSampleTable();

        // Act
        var sorted = table.Sort(("Category", SortDirection.Ascending));

        // Assert
        Assert.Equal("A", sorted.Rows[0]["Category"]);
        Assert.Equal("A", sorted.Rows[1]["Category"]);
        Assert.Equal("B", sorted.Rows[2]["Category"]);
        Assert.Equal("C", sorted.Rows[3]["Category"]);
    }

    [Fact]
    public void Sort_ByOneColumn_Descending()
    {
        // Arrange
        var table = CreateSampleTable();

        // Act
        var sorted = table.Sort(("Value", SortDirection.Descending));

        // Assert
        Assert.Equal(20, sorted.Rows[0]["Value"]);
        Assert.Equal(10, sorted.Rows[1]["Value"]);
        Assert.Equal(5, sorted.Rows[2]["Value"]);
        Assert.Equal(1, sorted.Rows[3]["Value"]);
    }

    [Fact]
    public void Sort_ByTwoColumns_MixedDirections()
    {
        // Arrange
        var table = CreateSampleTable();

        // Act
        var sorted = table.Sort(("Category", SortDirection.Ascending),
            ("Value", SortDirection.Descending));

        // Assert
        Assert.Equal("A", sorted.Rows[0]["Category"]);
        Assert.Equal(20, sorted.Rows[0]["Value"]);
        Assert.Equal("A", sorted.Rows[1]["Category"]);
        Assert.Equal(10, sorted.Rows[1]["Value"]);
        Assert.Equal("B", sorted.Rows[2]["Category"]);
        Assert.Equal("C", sorted.Rows[3]["Category"]);
    }

    [Fact]
    public void Sort_NoColumns_ReturnsOriginalTable()
    {
        // Arrange
        var table = CreateSampleTable();

        // Act
        var result = table.Sort(new string[0]);

        // Assert
        Assert.Equal(table.Rows.Count, result.Rows.Count);
        for (var i = 0; i < result.Rows.Count; i++)
        {
            Assert.Equal(table.Rows[i]["Category"], result.Rows[i]["Category"]);
            Assert.Equal(table.Rows[i]["Value"], result.Rows[i]["Value"]);
        }
    }

    [Fact]
    public void Sort_ShouldSortDataTableByMultipleColumns()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Age", typeof(int));

        table.Rows.Add("Alice", 30);
        table.Rows.Add("Bob", 25);
        table.Rows.Add("Alice", 22);
        table.Rows.Add("Charlie", 35);

        // Act
        var sortedTable = table.Sort("Name", "Age");

        // Assert
        Assert.Equal(4, sortedTable.Rows.Count);

        Assert.Equal("Alice", sortedTable.Rows[0]["Name"]);
        Assert.Equal(30, sortedTable.Rows[1]["Age"]);
        Assert.Equal("Bob", sortedTable.Rows[2]["Name"]);
        Assert.Equal("Charlie", sortedTable.Rows[3]["Name"]);
    }

    [Fact]
    public void Sort_WithNoColumns_ReturnsOriginalTable()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Column1", typeof(int));
        table.Rows.Add(1);
        table.Rows.Add(2);

        // Act
        var result = table.Sort(new string[0]);

        // Assert
        Assert.Equal(table.Rows.Count, result.Rows.Count);
        Assert.Equal(table.Rows[0][0], result.Rows[0][0]);
    }

    [Fact]
    public void SortDescending_NoColumns_ReturnsOriginalTable()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Test", typeof(int));
        table.Rows.Add(1);
        table.Rows.Add(2);

        // Act
        var sorted = table.SortDescending();

        // Assert
        Assert.Equal(2, sorted.Rows.Count);
        Assert.Equal(1, sorted.Rows[0]["Test"]);
        Assert.Equal(2, sorted.Rows[1]["Test"]);
    }

    [Fact]
    public void SortDescending_ShouldSortByMultipleColumnsDescending()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Value", typeof(int));

        table.Rows.Add("B", 5);
        table.Rows.Add("A", 20);
        table.Rows.Add("A", 10);
        table.Rows.Add("C", 1);

        // Act
        var sorted = table.SortDescending("Category", "Value");

        // Assert
        Assert.Equal("C", sorted.Rows[0]["Category"]);
        Assert.Equal("B", sorted.Rows[1]["Category"]);
        Assert.Equal("A", sorted.Rows[2]["Category"]);
        Assert.Equal(20, sorted.Rows[2]["Value"]);
        Assert.Equal(10, sorted.Rows[3]["Value"]);
    }

#if !NET48
    [Fact]
    public void ToJson_ConvertsDataTableToJsonArray()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("ID", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Rows.Add(1, "John");
        dataTable.Rows.Add(2, "Alice");

        // Act
        var json = dataTable.ToJson();

        // Assert
        Assert.Contains("{\"ID\":1,\"Name\":\"John\"}", json.Replace("\r", "").Replace("\n", "").Replace(" ", ""));
        Assert.Contains("{\"ID\":2,\"Name\":\"Alice\"}", json.Replace("\r", "").Replace("\n", "").Replace(" ", ""));
    }
#endif

    private DataTable CreateSampleTable()
    {
        var table = new DataTable();
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Value", typeof(int));

        table.Rows.Add("B", 5);
        table.Rows.Add("A", 20);
        table.Rows.Add("A", 10);
        table.Rows.Add("C", 1);

        return table;
    }
}