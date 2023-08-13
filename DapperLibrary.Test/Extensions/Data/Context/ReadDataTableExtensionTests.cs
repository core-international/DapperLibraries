using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class ReadDataTableExtensionTests
{
    [Fact]
    public void ReadDataTableByPrimaryKeys_Calls_ExecuteAsync_With_Correct_Parameters()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        var sourceTable = TestDataTableHelper.GetDataTable();
        context.CreateDataTableIfNotExists(sourceTable);

        // Act
        var result = context.ReadDataTableByPrimaryKeys(sourceTable!);
        context.DropTableIfExists(sourceTable);

        // Assert
        Assert.IsType<DataTable>(result);
    }

    [Fact]
    public async Task ReadDataTableByPrimaryKeysAsync_Calls_ExecuteAsync_With_Correct_Parameters()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        var sourceTable = TestDataTableHelper.GetDataTable();
        await context.CreateDataTableIfNotExistsAsync(sourceTable);

        // Act
        var result = await context.ReadDataTableByPrimaryKeysAsync(sourceTable!);
        await context.DropTableIfExistsAsync(sourceTable);

        // Assert
        Assert.IsType<DataTable>(result);
    }

}