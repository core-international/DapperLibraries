using DapperLibrary.Data;
using Newtonsoft.Json;
using Xunit;

namespace DapperLibrary.Test.Model;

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
        var expectedJson = JsonConvert.SerializeObject(columnDefinition);
        Assert.Equal(expectedJson, result);
    }
}