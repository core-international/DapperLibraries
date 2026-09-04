using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class DictionariesToTableExtenderTests
{
    [Fact]
    public void ToDatabaseTable_CreatesDataTableAndSavesIt()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dictionary = new Dictionary<string, Dictionary<string, string>>
        {
            {
                $"TableName1{Guid.NewGuid().ToString().Replace("-","")}", new Dictionary<string, string>
                {
                    {"Key1", "Value1"},
                    {"Key2", "Value2"}
                }
            },
            {
                $"TableName2{Guid.NewGuid().ToString().Replace("-","")}", new Dictionary<string, string>
                {
                    {"Key3", "Value3"},
                    {"Key4", "Value4"}
                }
            }
        };

        // Act
        var tables=dapperContext.ToDatabaseTables(dictionary);
        foreach (var table in tables)
        {
            dapperContext.DropTableIfExists(table.Key);
        }

        // Assert
        Assert.NotNull(tables);
    }

    [Fact]
    public void ToDatabaseTable_CreatesDataTableWithMaxLengthAndSavesIt()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var keyValueModels = new List<KeyValueModel>
        {
            new("Key1", "Value1"),
            new("Key2", "Value2")
        };
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-","")}";

        // Act
        var table=dapperContext.ToDatabaseTable(keyValueModels, tableName);
        dapperContext.DropTableIfExistsAsync(tableName);

        // Assert
        Assert.NotNull(table);
    }
}