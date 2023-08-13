using DapperLibrary.BaseTypes;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions;

public class ToDataTableExtensionsTests
{
    [Fact]
    public void ToDataTable_StringList_ReturnsDataTableWithOneColumn()
    {
        // Arrange
        var stringList = new List<string> { "A", "B", "C" };
        var columnName = "ColumnName";

        // Act
        var dataTable = stringList.ToDataTable(columnName);

        // Assert
        Assert.NotNull(dataTable);
#pragma warning disable xUnit2013
        Assert.Equal(1, dataTable.Columns.Count);
#pragma warning restore xUnit2013
        Assert.Equal(columnName, dataTable.Columns[0].ColumnName);

        // Check if the values are correctly added to the DataTable
        for (var i = 0; i < stringList.Count; i++)
        {
            Assert.Equal(stringList[i], dataTable.Rows[i][columnName]);
        }
    }

    [Fact]
    public void ToDataTable_GenericList_ReturnsDataTableWithCorrectColumns()
    {
        // Arrange
        var itemList = new List<TestItem>
        {
            new TestItem { Id = 1, Name = "Item1" },
            new TestItem { Id = 2, Name = "Item2" },
            new TestItem { Id = 3, Name = "Item3" }
        };

        // Act
        var dataTable = itemList.ToDataTable("TestTable");

        // Assert
        Assert.NotNull(dataTable);
        Assert.Equal("TestTable", dataTable.TableName);
        Assert.Equal(2, dataTable.Columns.Count);
        Assert.Equal("Id", dataTable.Columns[0].ColumnName);
        Assert.Equal("Name", dataTable.Columns[1].ColumnName);
        for (var i = 0; i < itemList.Count; i++)
        {
            Assert.Equal(itemList[i].Id, dataTable.Rows[i]["Id"]);
            Assert.Equal(itemList[i].Name, dataTable.Rows[i]["Name"]);
        }
    }
}