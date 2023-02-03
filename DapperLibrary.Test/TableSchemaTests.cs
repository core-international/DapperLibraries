using DapperLibrary.Cache;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Test.Fixtures;
using FluentAssertions;
using Xunit;

namespace DapperLibrary.Test;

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

        schemaTable.Length.Should().Be(3);
        schemaTable.Select(c => c.ColumnName).Should().BeEquivalentTo("A", "B", "C");
    }

    [Fact]
    public async Task GetTableColumnType()
    {
        Type columnType;
        using (var dataBase = MockedSqlDapperContext.GetInstance())
        {
            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
            var primaryKeySize = 100;
            await dataBase.CreateDataTableIfNotExistsAsync(dbFixture.DataTable, primaryKeySize).ConfigureAwait(false);
            await dataBase.SaveDataTableAsync(dbFixture.DataTable).ConfigureAwait(false);
            columnType = dataBase.GetColumnType("Temp", "A");

            await dataBase.DropTableIfExistsAsync(dbFixture.DataTable).ConfigureAwait(false);
        }

        Assert.Equal(typeof(string), columnType);
    }

    [Fact]
    public async Task GetTablePrimaryKeys()
    {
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

        primaryKeyColumnNames.Should().BeEquivalentTo("B", "A");
    }
}