using System.Data;
using DapperLibrary.Tables;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8601  
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.Tests.Model.Tables;

public class TableHavingRowsWithNullValueTests
{
    [Fact]
    public void Constructor_SetsTable()
    {
        // Arrange
        var dataTable = CreateDataTable();

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);

        // Assert
        Assert.Equal(dataTable, tableWithRowsWithNullValues.Table);
    }

    [Fact]
    public void ColumnNames_ReturnsCorrectColumnNames()
    {
        // Arrange
        var dataTable = CreateDataTable();

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);
        var columnNames = tableWithRowsWithNullValues.ColumnNames;

        // Assert
        Assert.Equal(new[] { "Column1", "Column2" }, columnNames);
    }

    [Fact]
    public void PrimaryKeyNames_ReturnsCorrectPrimaryKeyNames()
    {
        // Arrange
        var dataTable = CreateDataTable();
        dataTable.PrimaryKey = [dataTable.Columns["Column1"]]!;

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);
        var primaryKeyNames = tableWithRowsWithNullValues.PrimaryKeyNames;

        // Assert
        Assert.Equal(["Column1"], primaryKeyNames);
    }

    [Fact]
    public void Rows_ReturnsCorrectRowCount()
    {
        // Arrange
        var dataTable = CreateDataTable();
        dataTable.Rows.Add("TestValue1", "TestValue2");

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);
        var rowCount = tableWithRowsWithNullValues.Rows.Count;

        // Assert
        Assert.Equal(1, rowCount);
    }

    [Fact]
    public void Rows_EnumeratesCorrectRowWithNullValues()
    {
        // Arrange
        var dataTable = CreateDataTable();
        dataTable.Rows.Add("TestValue1", "TestValue2");

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);
        var firstRow = tableWithRowsWithNullValues.FirstOrDefault();

        // Assert
        Assert.NotNull(firstRow);
        Assert.Equal("TestValue1", firstRow["Column1"]);
    }

    [Fact]
    public void TableName_ReturnsCorrectTableName()
    {
        // Arrange
        var dataTable = CreateDataTable();
        dataTable.TableName = "TestTable";

        // Act
        var tableWithRowsWithNullValues = new TableHavingRowsWithNullValue(dataTable);
        var tableName = tableWithRowsWithNullValues.TableName;

        // Assert
        Assert.Equal("TestTable", tableName);
    }

    // Add more tests as needed

    private DataTable CreateDataTable()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        dataTable.Columns.Add("Column2", typeof(string));
        return dataTable;
    }
}