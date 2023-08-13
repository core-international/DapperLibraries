using DapperLibrary.Data.Manipulation;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Manipulation;

public class DataRowEnumerableExtensionTests
{
    [Fact]
    public void CopyToDataTableWithName_ReturnsDataTableWithCorrectTableName()
    {
        // Arrange
        var dataRows = TestDataTableHelper.CreateDataRows();
        var tableName = "TestTable";

        // Act
        var resultDataTable = dataRows.CopyToDataTableWithName(tableName);

        // Assert
        Assert.Equal(tableName, resultDataTable.TableName);
    }

    [Fact]
    public void CopyToDataTableWithName_ReturnsDataTableWithColumnsMatchingDataRows()
    {
        // Arrange
        var dataRows = TestDataTableHelper.CreateDataRows();
        var tableName = "TestTable";

        // Act
        var resultDataTable = dataRows.CopyToDataTableWithName(tableName);

        // Assert
        Assert.Equal(dataRows.First().Table.Columns.Count, resultDataTable.Columns.Count);
        for (int i = 0; i < dataRows.First().Table.Columns.Count; i++)
        {
            Assert.Equal(dataRows.First().Table.Columns[i].ColumnName, resultDataTable.Columns[i].ColumnName);
        }
    }
}