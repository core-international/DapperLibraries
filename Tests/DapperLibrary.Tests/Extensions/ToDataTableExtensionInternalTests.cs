using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Extensions;

public class ToDataTableExtensionInternalTests
{
    [Fact]
    public void ToDataTable_StringList_ReturnsDataTableWithOneColumn()
    {
        // Arrange
        var stringList = new List<string> { "A", "B", "C" };
        var columnName = new []{"ColumnName"};

        // Act
        var dataTable = stringList.ToDataTableAddingColumns(columnName);

        // Assert
        Assert.NotNull(dataTable);
#pragma warning disable xUnit2013
        Assert.Equal(1, dataTable.Columns.Count);
#pragma warning restore xUnit2013
        Assert.Equal(columnName[0], dataTable.Columns[0].ColumnName);

        // Check if the values are correctly added to the DataTable
        for (var i = 0; i < stringList.Count; i++)
        {
            Assert.Equal(stringList[i], dataTable.Rows[i][columnName[0]]);
        }
    }

    [Fact]
    public void ToDataTable_GenericList_ReturnsDataTableWithCorrectColumns()
    {
        // Arrange
        var itemList = new List<TestItem>
        {
            new() { Id = 1, Name = "Item1" },
            new() { Id = 2, Name = "Item2" },
            new() { Id = 3, Name = "Item3" }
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