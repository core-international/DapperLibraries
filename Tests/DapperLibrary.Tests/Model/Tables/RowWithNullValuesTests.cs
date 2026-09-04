using System.Data;
using DapperLibrary.Data;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Model.Tables;

public class RowWithNullValuesTests
{
    [Fact]
    public void Indexer_GetValue_ReturnsCorrectValue()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "TestValue";

        var rowWithNullValues = new RowWithNullValues(dataRow);

        // Act
        var value = rowWithNullValues["Column1"];

        // Assert
        Assert.Equal("TestValue", value);
    }

    [Fact]
    public void Indexer_SetValue_SetsCorrectValue()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();

        // Act
        _ = new RowWithNullValues(dataRow)
        {
            ["Column1"] = "TestValue"
        };

        // Assert
        Assert.Equal("TestValue", dataRow["Column1"]);
    }

    [Fact]
    public void ImplicitConversion_ToRow_ReturnsCorrectDataRow()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "TestValue";

        var rowWithNullValues = new RowWithNullValues(dataRow);

        // Act
        DataRow convertedDataRow = rowWithNullValues;

        // Assert
        Assert.Equal("TestValue", convertedDataRow["Column1"]);
    }

    [Fact]
    public void ImplicitConversion_FromRowWithNullValues_ReturnsCorrectRowWithNullValues()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "TestValue";

        RowWithNullValues rowWithNullValues = dataRow;

        // Act
        var value = rowWithNullValues["Column1"];

        // Assert
        Assert.Equal("TestValue", value);
    }

    [Fact]
    public void ToKeyValuePairs_ReturnsCorrectKeyValuePairs()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "TestValue";

        var rowWithNullValues = new RowWithNullValues(dataRow);

        // Act
        var keyValuePairs = rowWithNullValues.ToKeyValuePairs();

        // Assert
        Assert.Single(keyValuePairs);
        Assert.Equal("Column1", keyValuePairs[0].Key);
        Assert.Equal("TestValue", keyValuePairs[0].Value);
    }

    [Fact]
    public void GetEnumerator_ReturnsCorrectKeyValuePairs()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "TestValue";
        var rowWithNullValues = new RowWithNullValues(dataRow);

        // Act
        var keyValuePairs = rowWithNullValues.ToList();

        // Assert
        Assert.Single(keyValuePairs);
        Assert.Equal("Column1", keyValuePairs[0].Key);
        Assert.Equal("TestValue", keyValuePairs[0].Value);
    }
}