using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers.Fixtures;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class MergeTableTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture dbFixture;

    public MergeTableTests(DatabaseFixture fixture)
    {
        dbFixture = fixture;
    }

#if !NET48
    [Fact]
    public async Task MergeTables()
    {
        // Arrange
        int mergeDataTable;
        
        // Act
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.Operations.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            var dataTable = dbFixture.DataTable;
            var dataRow = dataTable!.NewRow();
            dataRow["A"] = "A1";
            dataRow["b"] = "B1";
            dataRow["c"] = "C1";
            dataTable.Rows.Add(dataRow);
            dataTable.Rows[0]["A"] = "AA";
            mergeDataTable = dataBase.MergeDataTable(dbFixture.DataTable);

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        // Assert
        Assert.Equal(2, mergeDataTable);
    }
#endif
}