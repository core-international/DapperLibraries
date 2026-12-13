using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

public class LoadDataTableFromSelectExtensionTests
{
    [Fact]
    public void LoadDataTableFromSelectWithConnection_ReturnsDataTable()
    {
        // Arrange
        var connectionStringName = "TestConnection";
        var select = "SELECT * FROM TestTable";
        var values = new object?[] { };
        using var context = TestDapperContext.GetInstance(connectionStringName);

        // Act
        var result = context?[connectionStringName].LoadDataTableFromSelect(select, values);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<DataTable>(result);
    }

    [Fact]
    public async Task LoadDataTableFromSelectWithConnectionAsync_ReturnsDataTable()
    {
        // Arrange
        var connectionStringName = "TestConnection";
        var select = "SELECT * FROM TestTable";
        var values = new object?[] { };
        var dataReader = Substitute.For<DbDataReader>();
        MockRead(dataReader);
        using var context = TestDapperContext.GetInstance(dataReader);

        // Act
        if (context != null)
        {
            var result = await context[connectionStringName].LoadDataTableFromSelectAsync(select, values);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<DataTable>(result);
        }
    }

    private static void MockRead(DbDataReader dataReader)
    {
        dataReader.Read().Returns(true, false);
    }

    [Fact]
    public async Task LoadDataTableFromSelectWithConnectionAsync_ReturnsEmptyDataTableIfDataReaderNull()
    {
        // Arrange
        using var context = TestDapperContext.GetInstance((DbDataReader?)null);
        var connectionStringName = "TestConnection";
        var dataTable = TestDataTableHelper.GetDataTable();
        if (context != null)
        {
            await context.CreateDataTableIfNotExistsAsync(dataTable);
        }
        var select = $"SELECT * FROM {dataTable.TableName}";
        var values = new object?[] { };

        // Act
        if (context != null)
        {
            var result = await context[connectionStringName].LoadDataTableFromSelectAsync(select, values);
            await context.DropTableIfExistsAsync(result);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<DataTable>(result);
            Assert.Empty(result.Rows);
        }
    }
}