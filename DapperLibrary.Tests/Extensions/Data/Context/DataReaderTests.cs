using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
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
            await dataBase.Operations.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            var tableName = dataTable.TableName;
            var reader = await dataBase.Operations.GetDataReaderAsync($"SELECT * FROM {dataBase.DatabaseModel.EncloseInIdentifiers(tableName)}").ConfigureAwait(false);
            readAsync = await reader!.ReadAsync();

            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
        }
        
        // Assert
        Assert.True(readAsync);
    }
}