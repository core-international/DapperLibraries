using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Conversions;

public class DataRowExtensionInternalTests
{
    [Fact]
    public void ToString_WithValidColumnName_ReturnsToStringResult()
    {
        // Arrange
        var columnName = "ColumnName";
        var expectedResult = "TestValue";
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add(columnName);
        var dataRow = dataTable.NewRow();
        dataTable.Rows.Add(dataRow);
        dataRow[columnName] = expectedResult;

        // Act
        var result = dataRow.ToString(columnName);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void IsNullOrEmpty_WithValidColumnName_ReturnsTrueIfValueIsNull()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        var columnName = "ColumnName";
        var dataRow = dataTable.NewRow();
        dataTable.Columns.Add(columnName);
        dataRow[columnName] = DBNull.Value;

        // Act
        var result = dataRow.IsNullOrEmpty(columnName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void StartsWith_WithValidColumnNameAndStringToSearch_ReturnsTrueIfStartsWith()
    {
        // Arrange
        var stringToSearch = "Test";
        var columnName = "ColumnName";
        var expectedResult = "TestValue";
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add(columnName);
        var dataRow = dataTable.NewRow();
        dataTable.Rows.Add(dataRow);
        dataRow[columnName] = expectedResult;

        // Act
        var result = dataRow.StartsWith(columnName, stringToSearch);

        // Assert
        Assert.True(result);
    }
}