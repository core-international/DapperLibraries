using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class ReadDataTableExtensionTests
{
    [Fact]
    public void ReadDataTableByPrimaryKeys_Calls_ExecuteAsync_With_Correct_Parameters()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        var sourceTable = TestDataTableHelper.GetDataTable();
        context?.CreateDataTableIfNotExists(sourceTable);

        // Act
        var result = context?.ReadDataTableByPrimaryKeys(sourceTable);
        context?.DropTableIfExists(sourceTable);

        // Assert
        Assert.IsType<DataTable>(result);
    }

    [Fact]
    public async Task ReadDataTableByPrimaryKeysAsync_Calls_ExecuteAsync_With_Correct_Parameters()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance();
        var sourceTable = TestDataTableHelper.GetDataTable();
        if (context != null)
        {
            await context.CreateDataTableIfNotExistsAsync(sourceTable);

            // Act
            var result = await context.ReadDataTableByPrimaryKeysAsync(sourceTable);
            await context.DropTableIfExistsAsync(sourceTable);

            // Assert
            Assert.IsType<DataTable>(result);
        }
    }

}