using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
            await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            var tableName = dataTable.TableName;
            dataTable = await dataBase.GetDataTableAsync($"SELECT * FROM {tableName}").ConfigureAwait(false);
            dataTable!.Rows[0]["A"] = "1";
            dataTable.TableName = tableName;
            saveDataTable = await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            scalar = await dataBase.GetScalarAsync<string>($"select A from {tableName} where a={{0}}", 1).ConfigureAwait(false);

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
            dataBase.SaveDataTable(dataTable);
            var tableName = dataTable.TableName;
            dataTable = dataBase.GetDataTable($"SELECT * FROM {tableName}");
            dataTable.Rows[0]["A"] = "1";
            dataTable.TableName = tableName;
            saveDataTable = dataBase.SaveDataTable(dataTable);
            scalar = dataBase.GetScalar<string>($"select A from {tableName} where a={{0}}", 1);

            dataBase.DropTableIfExists(dataTable);
        }

        // Assert
        Assert.Equal(1, saveDataTable);
        Assert.Equal("1", scalar);
    }
}