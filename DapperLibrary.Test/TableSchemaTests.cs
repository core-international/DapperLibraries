using System.Data;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test;

public class TableSchemaTests
{
    [Fact]
    public async Task GetTableColumnType()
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
        Type columnType;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
            columnType = dataBase.GetColumnType("Temp", "A");

            await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
        }

        Assert.Equal(typeof(string), columnType);
    }
}