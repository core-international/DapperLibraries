using System.Threading.Tasks;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Helpers;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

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
            var tableName = dataTable!.TableName;
            await dataBase.DropTableIfExistsAsync(tableName);
            dataBase.CreateTableIfNotExists(dataTable.TableName, dataTable, 10);
            saveDataTable = await dataBase.SaveDataTableAsync(dataTable);

            dataTable = await dataBase.GetDataTableAsync($"SELECT * FROM {dataTable.TableName}");
            dataTable!.Rows[0]["A"] = one;
            dataTable.TableName = tableName;
            saveUpdateDataTable = await dataBase.SaveDataTableAsync(dataTable);
            scalar = dataBase.GetScalar<string>($"select A from {dataTable.TableName} where a={{0}}", one);

            var tableTableName = dataTable.TableName;
            dataBase.DropTableIfExists(tableTableName);
        }

        const int two = 2;
        Assert.True(saveDataTable == (two));
        const int expected = 1;
        Assert.True(saveUpdateDataTable == (expected));
        Assert.True(scalar == (one));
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