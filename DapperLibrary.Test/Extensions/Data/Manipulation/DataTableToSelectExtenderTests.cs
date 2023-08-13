using System.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Manipulation;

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

    private DataTable? CreateDataTable()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        dataTable.Columns.Add("Column2", typeof(string));
        dataTable.Rows.Add("Value1", "Value2");
        dataTable.TableName = "TableName";
        return dataTable;
    }
}