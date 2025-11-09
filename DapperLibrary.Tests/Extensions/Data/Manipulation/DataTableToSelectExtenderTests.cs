using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Manipulation;

[Collection("Non-Parallel Collection")]
public class DataTableToSelectExtenderTests
{
    [Fact]
    public void ToSelect_ReturnsCorrectSelectStatement()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = CreateDataTable();

        // Act
        var selectStatement = dapperContext.ToSelect(dataTable, "Column1", "Column2");

        // Assert
        Assert.Equal("SELECT  'Value1' [Column1],  'Value2' [Column2]", selectStatement);
    }

    private DataTable CreateDataTable()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        dataTable.Columns.Add("Column2", typeof(string));
        dataTable.Rows.Add("Value1", "Value2");
        dataTable.TableName = "TableName";
        return dataTable;
    }
}