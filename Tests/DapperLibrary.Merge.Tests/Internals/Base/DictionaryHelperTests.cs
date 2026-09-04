using DapperLibrary.Base;

namespace DapperLibrary.Merge.Tests.Base;

public class DictionaryHelperTests
{
    [Fact]
    public void ToDictionary_ReturnsCorrectMapping()
    {
        var allowDbNulls = new[] { true, false, true };
        var fieldNames = new[] { "Id", "Name", "Age" };

        var result = DictionaryHelper.ToDictionary(allowDbNulls, fieldNames);

        Assert.Equal(3, result.Count);
        Assert.True(result["Id"]);
        Assert.False(result["Name"]);
        Assert.True(result["Age"]);
    }

    [Fact]
    public void ToDictionary_ReturnsEmpty_WhenFieldNamesIsNull()
    {
        var allowDbNulls = new[] { true, false };

        var result = DictionaryHelper.ToDictionary(allowDbNulls, null);

        Assert.Empty(result);
    }

    [Fact]
    public void ToDictionary_ReturnsEmpty_WhenArraysAreEmpty()
    {
        var allowDbNulls = Array.Empty<bool>();
        var fieldNames = Array.Empty<string>();

        var result = DictionaryHelper.ToDictionary(allowDbNulls, fieldNames);

        Assert.Empty(result);
    }
}