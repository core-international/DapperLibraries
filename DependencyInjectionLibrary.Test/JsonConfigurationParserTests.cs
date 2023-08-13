namespace DependencyInjectionLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class JsonConfigurationParserTests
{
#if NET35 || NET40
    public void Parse_Should_Parse_Single_Level_Json()
    {
        var items = new (string json, string key, string expectedValue)[]
        {
            new ("{\"key\": \"value\"}", "key", "value"),
            new ("{\"nested\":{\"inner\":\"data\"}}", "nested:inner", "data")
        };
        foreach (var item in items)
        {
            Parse_Should_Parse_Single_Level_Json(item.json, item.key, item.expectedValue);
        }
    }

    private void Parse_Should_Parse_Single_Level_Json(string json, string key, string expectedValue)
#else
    [Theory]
    [InlineData("{\"key\": \"value\"}", "key", "value")]
    [InlineData("{\"nested\":{\"inner\":\"data\"}}", "nested:inner", "data")]
    public void Parse_Should_Parse_Single_Level_Json(string json, string key, string expectedValue)
#endif
    {
        // Arrange
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.TryGetValue(key, out var value));
        Assert.IsTrue(expectedValue == value);
#else
        Assert.True(result.TryGetValue(key, out var value));
        Assert.Equal(expectedValue, value);
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void Parse_Should_Parse_Arrays()
    {
        // Arrange
        var json = "{\"array\": [1, 2, 3]}";
        var expectedArray = new[] { "1", "2", "3" };

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.TryGetValue("array:0", out var value0));
        Assert.IsTrue(result.TryGetValue("array:1", out var value1));
        Assert.IsTrue(result.TryGetValue("array:2", out var value2));
        Assert.IsTrue(expectedArray[0] == value0);
        Assert.IsTrue(expectedArray[1] == value1);
        Assert.IsTrue(expectedArray[2] == value2);
#else
        Assert.True(result.TryGetValue("array:0", out var value0));
        Assert.True(result.TryGetValue("array:1", out var value1));
        Assert.True(result.TryGetValue("array:2", out var value2));
        Assert.Equal(expectedArray[0], value0);
        Assert.Equal(expectedArray[1], value1);
        Assert.Equal(expectedArray[2], value2);
#endif
    }


#if NET35 || NET40
    public void Parse_Should_Parse_Different_Value_Types()
    {
        var items = new (string json, string key, string expectedValue)[]
        {
            new ("{\"boolValue\": true}", "boolValue", "True"),
            new ("{\"intValue\": 42}", "intValue", "42"),
            new ("{\"floatValue\": 3.14}", "floatValue", "3.14"),
            new ("{\"stringValue\": \"hello\"}", "stringValue", "hello")
        };
        foreach (var item in items)
        {
            Parse_Should_Parse_Single_Level_Json(item.json, item.key, item.expectedValue);
        }
    }

    public void Parse_Should_Parse_Different_Value_Types(string json, string key, string expectedValue)
#else
    [Theory]
    [InlineData("{\"boolValue\": true}", "boolValue", "True")]
    [InlineData("{\"intValue\": 42}", "intValue", "42")]
    [InlineData("{\"floatValue\": 3.14}", "floatValue", "3.14")]
    [InlineData("{\"stringValue\": \"hello\"}", "stringValue", "hello")]
    public void Parse_Should_Parse_Different_Value_Types(string json, string key, string expectedValue)
#endif
    {
        // Arrange
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.TryGetValue(key, out var value));
        Assert.IsTrue(expectedValue == value);
#else
        Assert.True(result.TryGetValue(key, out var value));
        Assert.Equal(expectedValue, value);
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void Parse_Should_Handle_Nested_Objects()
    {
        // Arrange
        var json = "{\"outer\":{\"inner\":\"nested\"}}";

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.TryGetValue("outer:inner", out var value));
        Assert.IsTrue("nested" == value);
#else
        Assert.True(result.TryGetValue("outer:inner", out var value));
        Assert.Equal("nested", value);
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void Parse_Should_Handle_Null_Values()
    {
        // Arrange
        var json = "{\"nullValue\": null}";

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.TryGetValue("nullValue", out var value));
        Assert.IsTrue(string.Empty == value);
#else
        Assert.True(result.TryGetValue("nullValue", out var value));
        Assert.Equal(string.Empty, value);
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void Parse_Should_Handle_Empty_Json()
    {
        // Arrange
        var json = string.Empty;

        // Act
        var result = JsonConfigurationParser.Parse(json);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result.Count == 0);
#else
        Assert.Empty(result);
#endif
    }
}