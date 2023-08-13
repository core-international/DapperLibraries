using System.Threading.Tasks;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Helpers;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test;

public class DataTableTests
{
    [Test]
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
            dataBase.DropTableIfExists(tableName);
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
        Assert.That(saveDataTable, Is.EqualTo(two));
        const int expected = 1;
        Assert.That(saveUpdateDataTable, Is.EqualTo(expected));
        Assert.That(scalar, Is.EqualTo(one));
    }

    [Test]
    public void ToSelectTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        string? select;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            select = dataBase.ToSelect(dataTable);
            dataBase.DropTableIfExists(dataTable);
        }

        Assert.That(!string.IsNullOrEmpty(select));
    }
}