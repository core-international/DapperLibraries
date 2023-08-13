using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class DataReaderTests
{
    [Fact]
    public async Task GetDataReaderTests()
    {
        // Arrange
        var dataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-","")}");
        dataTable.Columns.Add("A");
        dataTable.Columns.Add("B");
        dataTable.Columns.Add("C");
        var dataRow = dataTable.NewRow();
        dataRow["A"] = "A";
        dataRow["b"] = "B";
        dataRow["c"] = "C";
        dataTable.Rows.Add(dataRow);
        bool readAsync;

        // Act
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
            await dataBase.CreateDataTableIfNotExistsAsync(dataTable).ConfigureAwait(false);
            await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            var tableName = dataTable.TableName;
            var reader = await dataBase.GetDataReaderAsync($"SELECT * FROM {dataBase.EncloseInIdentifiers(tableName)}").ConfigureAwait(false);
            readAsync = await reader!.ReadAsync();

            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
        }
        
        // Assert
        Assert.True(readAsync);
    }
}