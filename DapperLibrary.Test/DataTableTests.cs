
using System.Data;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using WindowsFormsLibrary.Handlers;
using Xunit;

namespace DapperLibrary.Test;

public class DataTableTests
{
    [Fact]
    public async Task DataAdapterTestsAsync()
    {
        var dataTable = new DataTable("Temp");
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
            scalar = await dataBase.GetScalarAsync<string>("select A from temp where a={0}", 1).ConfigureAwait(false);

            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
        }

        Assert.Equal(1, saveDataTable);
        Assert.Equal("1", scalar);
    }

    [Fact]
    public void DataAdapterTests()
    {
        WaitUtilityHelper.SetupWaitUtility();

        DoDataAdapterTests();
    }

    [Fact]
    public void DataAdapterTestsRunInOtherTask()
    {
        WaitUtilityHelper.ResetWaitUtility();

        DoDataAdapterTests();
    }

    private static void DoDataAdapterTests()
    {
        var dataTable = new DataTable("Temp");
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
            scalar = dataBase.GetScalar<string>("select A from temp where a={0}", 1);

            dataBase.DropTableIfExists(dataTable);
        }

        Assert.Equal(1, saveDataTable);
        Assert.Equal("1", scalar);
    }
}