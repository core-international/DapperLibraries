using DapperLibrary.Data;
using DapperLibrary.Data.Statements;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Internals;

[Collection("Non-Parallel Collection")]
public class ToSelectUtilityTests
{
    [Fact]
    public void ToSelect_ReturnsExpectedString()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetEmptyDataTable();

        var toSelectUtility = new DapperContextToSelect(dapperContext, dataTable);

        // Act
        var result = toSelectUtility.ToSelect(false, false, "Column1", "Column2");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void ToSelect_WithDatabase_ReturnsExpectedStringAndValues()
    {
        // Arrange
        using var database = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1");
        dataTable.Rows.Add("Value1");

        var toSelectUtility = new DapperContextToSelect(database, dataTable);

        // Act
        var result = toSelectUtility.ToSelect(database, out var values, false, false, true, "Column1");

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(values);
        Assert.Single(values);
        Assert.Equal("Value1", values[0]);
    }
}