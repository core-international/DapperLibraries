using DapperLibrary.Data;
using Newtonsoft.Json;
using Xunit;

namespace DapperLibrary.Tests.Model;

public class ColumnDefinitionTests
{
    [Fact]
    public void ToString_ReturnsJsonRepresentation()
    {
        // Arrange
        var columnName = "ColumnName";
        var columnType = typeof(int);
        var columnDefinition = new ColumnDefinition(columnName, columnType);

        // Act
        var result = columnDefinition.ToString();

        // Assert
#if !NETFRAMEWORK
        var expectedJson = System.Text.Json.JsonSerializer.Serialize(new
        {
            columnDefinition.ColumnName,
            ColumnType=columnDefinition.ColumnType.FullName
        });
#else
        var expectedJson = JsonConvert.SerializeObject(columnDefinition);
#endif
        Assert.Equal(expectedJson, result);
    }
}