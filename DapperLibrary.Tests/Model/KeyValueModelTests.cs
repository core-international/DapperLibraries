using DapperLibrary.DbContexts.Data;
using Xunit;

namespace DapperLibrary.Tests.Model;

public class KeyValueModelTests
{
    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        // Arrange
        var key = "Key";
        var value = "Value";
        var keyValueModel = new KeyValueModel(key, value);

        // Act
        var result = keyValueModel.ToString();

        // Assert
        var expectedString = $"{{ Key = {key}, Value = {value} }}";
        Assert.Equal(expectedString, result);
    }

    [Fact]
    public void Equals_ReturnsTrueForEqualObjects()
    {
        // Arrange
        var key = "Key";
        var value = "Value";
        var keyValueModel1 = new KeyValueModel(key, value);
        var keyValueModel2 = new KeyValueModel(key, value);

        // Act
        var result = keyValueModel1.Equals(keyValueModel2);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Equals_ReturnsFalseForDifferentObjects()
    {
        // Arrange
        var keyValueModel1 = new KeyValueModel("Key1", "Value1");
        var keyValueModel2 = new KeyValueModel("Key2", "Value2");

        // Act
        var result = keyValueModel1.Equals(keyValueModel2);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetHashCode_ReturnsSameValueForEqualObjects()
    {
        // Arrange
        var key = "Key";
        var value = "Value";
        var keyValueModel1 = new KeyValueModel(key, value);
        var keyValueModel2 = new KeyValueModel(key, value);

        // Act
        var hash1 = keyValueModel1.GetHashCode();
        var hash2 = keyValueModel2.GetHashCode();

        // Assert
        Assert.Equal(hash1, hash2);
    }
}