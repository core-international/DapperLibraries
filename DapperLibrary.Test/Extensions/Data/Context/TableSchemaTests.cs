using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Test.Helpers.Fixtures;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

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
            await dataBase.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            schemaTable = dataBase.GetSchemaTable(dbFixture.DataTable.TableName);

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
            await dataBase.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            columnType = dataBase.GetColumnType(dbFixture.DataTable.TableName, "A");

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        // Assert
        Assert.Equal(typeof(string), columnType);
    }

    [Fact]
    public async Task GetTablePrimaryKeys()
    {
        // Arrange and Act
        IEnumerable<string> primaryKeyColumnNames;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            primaryKeyColumnNames = dataBase.GetPrimaryKeyColumnNames(dbFixture.DataTable.TableName);

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        // Assert
        var strings = primaryKeyColumnNames.ToArray();
        Assert.True(strings.Length == 2);
        Assert.True(strings.Any(i => i == "A"));
        Assert.True(strings.Any(i => i == "B"));
    }
}