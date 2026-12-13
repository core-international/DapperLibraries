using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class LoadDataTableExtensionTests
{
    [Fact]
    public async Task LoadDataTableWithConnectionAsync_Creates_DataTable_With_Correct_Data()
    {
        // Arrange
        var dbConnection = Substitute.For<DbConnection>();
        var dapperContext = TestDapperContext.GetInstance(dbConnection);
        var connectionStringName = "TestConnection";
        var dataTable = TestDataTableHelper.GetDataTable();
        if (dapperContext != null)
        {
            await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        }
        var whereClause = "Id = 0";
        var values = new object[] { };

        var dbCommand = Substitute.For<DbCommand>();
        dbConnection.CreateCommand().Returns(dbCommand);

        var reader = Substitute.For<DbDataReader>();
        dbCommand.ExecuteReaderAsync().Returns(reader);

        // Act
        DataTable? result = null;
        if(dapperContext != null)
        {
            result = await dapperContext[connectionStringName].LoadDataTableAsync(dataTable, whereClause, values);
            await dapperContext.DropTableIfExistsAsync(dataTable);
        }

        // Assert
        Assert.Equal(0, result!.Rows.Count);
    }

    // Write similar tests for other methods
}