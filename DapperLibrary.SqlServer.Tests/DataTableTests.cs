using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class DataTableTests
{
    [Fact]
    public async Task SaveTableTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        int saveDataTable;
        string? scalar;
        const string one = "1";
        int saveUpdateDataTable;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            var tableName = dataTable.TableName;
            await dataBase![dataBase.ConnectionStringToRead].DropTableIfExistsAsync(tableName);
            dataBase.CreateTableIfNotExists(dataTable.TableName, dataTable, 10);
            saveDataTable = await dataBase.Operations.SaveDataTableAsync(dataTable);

            dataTable = await dataBase.Operations.GetDataTableAsync($"SELECT * FROM {dataTable.TableName}");
            dataTable!.Rows[0]["A"] = one;
            dataTable.TableName = tableName;
            saveUpdateDataTable = await dataBase.Operations.SaveDataTableAsync(dataTable);
            scalar = dataBase.Operations.GetScalar<string>($"select A from {dataTable.TableName} where a={{0}}", one);

            var tableTableName = dataTable.TableName;
            await dataBase.DropTableIfExistsAsync(tableTableName);
        }

        const int two = 2;
        Assert.True(saveDataTable == two);
        const int expected = 1;
        Assert.True(saveUpdateDataTable == expected);
        Assert.True(scalar == one);
    }

    [Fact]
    public void ToSelectTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        string? select;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            select = dataBase.ToSelect(dataTable);
            dataBase.DropTableIfExists(dataTable);
        }

        Assert.True(!string.IsNullOrEmpty(select));
    }
}