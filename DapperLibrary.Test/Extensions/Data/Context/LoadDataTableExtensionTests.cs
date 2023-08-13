using System.Data.Common;
using DapperLibrary.Data.Context;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        var whereClause = "Id = 0";
        var values = new object[] { };

        var dbCommand = Substitute.For<DbCommand>();
        dbConnection.CreateCommand().Returns(dbCommand);

        var reader = Substitute.For<DbDataReader>();
        dbCommand.ExecuteReaderAsync().Returns(reader);

        // Act
        var result = await dapperContext.LoadDataTableWithConnectionAsync(connectionStringName, dataTable, whereClause, values);
        await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.Equal(0, result.Rows.Count);
    }

    // Write similar tests for other methods
}