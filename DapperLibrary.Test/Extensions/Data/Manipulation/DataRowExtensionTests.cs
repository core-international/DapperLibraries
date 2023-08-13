using System.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Manipulation;

public class DataRowExtensionTests
{
    [Fact]
    public void GetValue_ExistingColumn_ReturnsCorrectValue()
    {
        // Arrange
        var row = CreateDataRow();
        var columnName = "Column1";

        // Act
        var value = row.GetValue<string>(columnName);

        // Assert
        Assert.Equal("Value1", value);
    }

    [Fact]
    public void GetValue_NonExistingColumn_ReturnsNull()
    {
        // Arrange
        var row = CreateDataRow();
        var columnName = "NonExistingColumn";

        // Act
        var value = row.GetValue<string>(columnName);

        // Assert
        Assert.Null(value);
    }

    [Fact]
    public void GetValue_ColumnWithDBNullValue_ReturnsNull()
    {
        // Arrange
        var row = CreateDataRow();
        var columnName = "Column2";
        row["Column2"] = DBNull.Value;

        // Act
        var value = row.GetValue<int?>(columnName);

        // Assert
        Assert.Null(value);
    }

    [Fact]
    public void ToDictionary_ReturnsCorrectDictionary()
    {
        // Arrange
        var row = CreateDataRow();

        // Act
        var dictionary = row.ToDictionary();

        // Assert
        Assert.NotNull(dictionary);
        Assert.Equal(2, dictionary.Count);
        Assert.Equal("Value1", dictionary["Column1"]);
        Assert.Equal(2, dictionary["Column2"]);
    }

    private DataRow CreateDataRow()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        dataTable.Columns.Add("Column2", typeof(int));

        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "Value1";
        dataRow["Column2"] = 2;

        dataTable.Rows.Add(dataRow);
        return dataRow;
    }
}