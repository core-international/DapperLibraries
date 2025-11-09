namespace DependencyInjectionLibrary.Test;

public class JsonConfigurationParserTests
{
    [Theory]
    [InlineData("{\"key\": \"value\"}", "key", "value")]
    [InlineData("{\"nested\":{\"inner\":\"data\"}}", "nested:inner", "data")]
    public void Parse_Should_Parse_Single_Level_Json(string json, string key, string expectedValue)
    {
        // Arrange
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.True(result.TryGetValue(key, out var value));
        Assert.Equal(expectedValue, value);
    }

    [Fact]
    public void Parse_Should_Parse_Arrays()
    {
        // Arrange
        var json = "{\"array\": [1, 2, 3]}";
        var expectedArray = new[] { "1", "2", "3" };

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.True(result.TryGetValue("array:0", out var value0));
        Assert.True(result.TryGetValue("array:1", out var value1));
        Assert.True(result.TryGetValue("array:2", out var value2));
        Assert.Equal(expectedArray[0], value0);
        Assert.Equal(expectedArray[1], value1);
        Assert.Equal(expectedArray[2], value2);
    }

    [Theory]
    [InlineData("{\"boolValue\": true}", "boolValue", "True")]
    [InlineData("{\"intValue\": 42}", "intValue", "42")]
    [InlineData("{\"floatValue\": 3.14}", "floatValue", "3.14")]
    [InlineData("{\"stringValue\": \"hello\"}", "stringValue", "hello")]
    public void Parse_Should_Parse_Different_Value_Types(string json, string key, string expectedValue)
    {
        // Arrange
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.True(result.TryGetValue(key, out var value));
        Assert.Equal(expectedValue, value);
    }

    [Fact]
    public void Parse_Should_Handle_Nested_Objects()
    {
        // Arrange
        var json = "{\"outer\":{\"inner\":\"nested\"}}";

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.True(result.TryGetValue("outer:inner", out var value));
        Assert.Equal("nested", value);
    }

    [Fact]
    public void Parse_Should_Handle_Null_Values()
    {
        // Arrange
        var json = "{\"nullValue\": null}";

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.True(result.TryGetValue("nullValue", out var value));
        Assert.Equal(string.Empty, value);
    }

    [Fact]
    public void Parse_Should_Handle_Empty_Json()
    {
        // Arrange
        var json = string.Empty;

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
        Assert.Empty(result);
    }
}