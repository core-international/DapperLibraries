using DapperLibrary.BaseTypes;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.BaseTypes;

public class ToDataTableTests
{
    [Fact]
    public void ToDataTable_ConvertsListToDataTable()
    {
        // Arrange
        var dataList = new List<TestEntity>
        {
            new TestEntity { Id = 1, Name = "Item1" },
            new TestEntity { Id = 2, Name = "Item2" },
            new TestEntity { Id = 3, Name = "Item3" }
        };

        // Act
        var dataTable = dataList.ToDataTable();

        // Assert
        Assert.NotNull(dataTable);
        Assert.Equal(2, dataTable.Columns.Count); // Assuming TestEntity has two properties
        Assert.Equal(dataList.Count, dataTable.Rows.Count);
    }

    [Fact]
    public void ToDataTable_HandleNullValues()
    {
        // Arrange
        var dataList = new List<TestEntity>
        {
            new TestEntity { Id = 1, Name = null },
            new TestEntity { Id = 2, Name = "Item2" },
            new TestEntity { Id = 3, Name = "Item3" }
        };

        // Act
        var dataTable = dataList.ToDataTable();

        // Assert
        Assert.NotNull(dataTable);
        Assert.Equal(2, dataTable.Columns.Count);
        Assert.Equal(dataList.Count, dataTable.Rows.Count);
        Assert.True(dataTable.Rows[0]["Name"] is DBNull);
        Assert.Equal("Item2", dataTable.Rows[1]["Name"]);
    }

}