using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class DataTableTests
{
    [Fact]
    public async Task DataAdapterTestsAsync()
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
        int saveDataTable;
        string? scalar;

        //Act
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.Operations.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            var tableName = dataTable.TableName;
            dataTable = await dataBase.Operations.GetDataTableAsync($"SELECT * FROM {tableName}").ConfigureAwait(false);
            dataTable!.Rows[0]["A"] = "1";
            dataTable.TableName = tableName;
            saveDataTable = await dataBase.Operations.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            scalar = await dataBase.Operations.GetScalarAsync<string>($"select A from {tableName} where a={{0}}", 1).ConfigureAwait(false);

            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
        }

        // Assert
        Assert.Equal(1, saveDataTable);
        Assert.Equal("1", scalar);
    }

    [Fact]
    public void DataAdapterTests()
    {
        DoDataAdapterTests();
    }

    [Fact]
    public void DataAdapterTestsRunInOtherTask()
    {
        DoDataAdapterTests();
    }

    private static void DoDataAdapterTests()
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
        int saveDataTable;
        string? scalar;

        // Act
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            dataBase.DropTableIfExists(dataTable);
            var primaryKeySize = 100;
            dataBase.CreateDataTableIfNotExists(dataTable, primaryKeySize);
            dataBase.Operations.SaveDataTable(dataTable);
            var tableName = dataTable.TableName;
            dataTable = dataBase.Operations.GetDataTable($"SELECT * FROM {tableName}");
            dataTable!.Rows[0]["A"] = "1";
            dataTable.TableName = tableName;
            saveDataTable = dataBase.Operations.SaveDataTable(dataTable);
            scalar = dataBase.Operations.GetScalar<string>($"select A from {tableName} where a={{0}}", 1);

            dataBase.DropTableIfExists(dataTable);
        }

        // Assert
        Assert.Equal(1, saveDataTable);
        Assert.Equal("1", scalar);
    }
}