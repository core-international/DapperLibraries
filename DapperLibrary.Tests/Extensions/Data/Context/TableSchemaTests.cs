using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers.Fixtures;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class TableSchemaTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture dbFixture;

    public TableSchemaTests(DatabaseFixture fixture)
    {
        dbFixture = fixture;
    }

    [Fact]
    public async Task GetSchemaTable()
    {
        // Arrange & Act
        SchemaTable[] schemaTable;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.Operations.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            schemaTable = ((DapperContext)dataBase).DapperSchema.GetSchemaTable(dbFixture.DataTable!.TableName);

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        // Assert
        Assert.Equal(3, schemaTable.Length);
        var strings = schemaTable.Select(c => c.ColumnName).ToArray();
        Assert.True(strings.Length == 3);
        Assert.True(strings[0] == "A");
        Assert.True(strings[1] == "B");
        Assert.True(strings[2] == "C");
    }

    [Fact]
    public async Task GetTableColumnType()
    {
        // Arrange and Act
        Type columnType;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.Operations.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            columnType = ((DapperContext)dataBase).DapperSchema.GetColumnType(dbFixture.DataTable!.TableName, "A");

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        // Assert
        Assert.Equal(typeof(string), columnType);
    }
}