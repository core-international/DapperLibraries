using System.Data.Common;
using DapperLibrary.BaseTypes;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.BaseTypes;

public class ValueExtensionTests
{
    [Fact]
    public void Value_GenericDbDataReader_ReturnsCorrectValue()
    {
        // Arrange
        var columnName = "ColumnName";
        var expectedValue = 42;

        var dbDataReader = Substitute.For<DbDataReader>();
        dbDataReader[columnName].Returns(expectedValue);

        // Act
        var result = dbDataReader.Value<int>(columnName);

        // Assert
        Assert.Equal(expectedValue, result);
    }

    [Fact]
    public void Value_GenericDataRow_ReturnsCorrectValue()
    {
        // Arrange
        var columnName = "ColumnName";
        var expectedValue = "TestString";

        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add(columnName);
        var dataRow = dataTable.NewRow();
        dataRow[columnName] = expectedValue;

        // Act
        var result = dataRow.Value<string>(columnName);

        // Assert
        Assert.Equal(expectedValue, result);
    }

}