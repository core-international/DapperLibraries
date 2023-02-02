using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Test.Fixtures;
using System.Data;
using DapperLibrary.Extensions;
using Xunit;

namespace DapperLibrary.Test;

public class MergeTableTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture dbFixture;

    public MergeTableTests(DatabaseFixture fixture)
    {
        dbFixture = fixture;
    }

    [Fact]
    public async Task MergeTables()
    {
        int mergeDataTable;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            var dataTable = dbFixture.DataTable;
            var dataRow = dataTable.NewRow();
            dataRow["A"] = "A1";
            dataRow["b"] = "B1";
            dataRow["c"] = "C1";
            dataTable.Rows.Add(dataRow);
            dataTable.Rows[0]["A"] = "AA";
            mergeDataTable = dataBase.MergeDataTable(dbFixture.DataTable);

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        Assert.Equal(2, mergeDataTable);
    }

}