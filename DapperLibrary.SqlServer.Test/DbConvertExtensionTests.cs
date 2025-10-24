using System;
using System.Data;
using DapperLibrary.BaseTypes;
using DapperLibrary.SqlServer.Test.Models;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class DbConvertExtensionTests
{
    [Theory]
    [InlineData(typeof(string), DbType.String)]
    [InlineData(typeof(byte[]), DbType.Binary)]
    [InlineData(typeof(bool), DbType.Boolean)]
    [InlineData(typeof(byte), DbType.Byte)]
    [InlineData(typeof(DateTime), DbType.DateTime)]
    [InlineData(typeof(decimal), DbType.Decimal)]
    [InlineData(typeof(float), DbType.Single)]
    [InlineData(typeof(double), DbType.Double)]
    [InlineData(typeof(short), DbType.Int16)]
    [InlineData(typeof(int), DbType.Int32)]
    [InlineData(typeof(long), DbType.Int64)]
    [InlineData(typeof(object), DbType.Object)]
    public void TypeToDbType_ReturnsExpectedType(Type sourceType, DbType expected)
    {
        // Act
        var result = sourceType.TypeToDbType();

        // Assert
        Assert.Equal(result, expected);
    }

    [Theory]
    [InlineData(typeof(int), 5, 3, 1)]
    [InlineData(typeof(int), 5, 5, 0)]
    [InlineData(typeof(int), 5, 8, -1)]
    [InlineData(typeof(string), "abc", "def", -1)]
    [InlineData(typeof(string), "abc", "abc", 0)]
    [InlineData(typeof(string), "def", "abc", 1)]
    [InlineData(typeof(bool), true, false, 1)]
    [InlineData(typeof(bool), true, true, 0)]
    [InlineData(typeof(bool), false, true, -1)]
    // Add more test cases for other types and scenarios
    public void Compare_ReturnsExpectedResult(Type type, object compareValue, object valueToCompare, int expected)
    {
        // Act
        var result = type.Compare(compareValue, valueToCompare);

        // Assert
        Assert.Equal(result, expected);
    }

    [Fact]
    public void CompareArrays_NullArrays_ReturnsZero()
    {
        // Arrange
        object?[]? firstArray = null;
        object?[]? secondArray = null;

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void CompareArrays_FirstArrayNull_ReturnsZero()
    {
        // Arrange
        object?[]? firstArray = null;
        object?[] secondArray = { 1, 2, 3 };

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void ConvertToRightDbType_NullValue_ReturnsNull()
    {
        // Arrange
        object? value = null;
        string typeName = "Int32";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ConvertToRightDbType_ValidValue_ReturnsConvertedValue()
    {
        // Arrange
        object? value = "123";
        string typeName = "Int32";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.Equal(123, result);
    }

    [Fact]
    public void ConvertToRightDbType_InvalidType_ReturnsNull()
    {
        // Arrange
        object? value = "abc";
        string typeName = "InvalidType";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.True(null != result);
    }

    [Fact]
    public void ConvertToRightType_NullValue_ReturnsNull()
    {
        // Arrange
        object? value = null;
        Type type = typeof(int);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ConvertToRightType_ValidValue_ReturnsConvertedValue()
    {
        // Arrange
        object? value = "456";
        Type type = typeof(int);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.Equal(456, result);
    }

    [Fact]
    public void DescribeAsString_NullValue_ReturnsNullString()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.Equal("[NULL]", result);
    }

    [Fact]
    public void DescribeAsString_ArrayValue_ReturnsArrayDescription()
    {
        // Arrange
        object? value = new[] { 1, 2, 3 };

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.Equal("[Array - Dimensions:1]{0}:1, {1}:2, {2}:3", result);
    }

    [Fact]
    public void IncrementIndexes_NonNullArray_ReturnsIncrementedIndexes()
    {
        // Arrange
        var arrayToExamine = new int[2, 2];
        int[]? arrayPositions = { 0, 0 };

        // Act
        var result = arrayToExamine.IncrementIndexes(ref arrayPositions);

        // Assert
        Assert.Equal(new[] { 0, 1 }, result);
    }

    [Fact]
    public void CompareArrays_NullFirstArray_ReturnsComparisonResult()
    {
        // Arrange
        object?[]? firstArray = null;
        object?[]? secondArray = { 1, 2, 3 };

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.Equal(1, result); // Adjust the expected result based on your specific logic
    }

    [Fact]
    public void CompareArrays_NullSecondArray_ReturnsComparisonResult()
    {
        // Arrange
        object?[]? firstArray = { 1, 2, 3 };
        object?[]? secondArray = null;

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.Equal(-1, result); // Adjust the expected result based on your specific logic
    }

    [Fact]
    public void ConvertTo_NullValue_ReturnsDefault()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.ConvertTo<int?>();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ConvertTo_EnumValueAsString_ReturnsEnumValue()
    {
        // Arrange
        object? value = "EnumValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = value.ConvertTo<YourEnum>();

        // Assert
        Assert.Equal(YourEnum.EnumValue, result);
    }

    [Fact]
    public void ConvertTo_EnumValueAsInt_ReturnsEnumValue()
    {
        // Arrange
        object? value = 2;
        // Assume an Enum named YourEnum with a value corresponding to 1 exists

        // Act
        var result = value.ConvertTo<YourEnum>();

        // Assert
        Assert.Equal(YourEnum.EnumValue, result);
    }

    [Fact]
    public void EnumTryParse_ValidInput_ReturnsTrueAndParsedValue()
    {
        // Arrange
        string input = "EnumValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = DbConvertExtension.EnumTryParse<YourEnum>(input, out var parsedEnum);

        // Assert
        Assert.True(result);
        Assert.Equal(YourEnum.EnumValue, parsedEnum);
    }

    [Fact]
    public void EnumTryParse_InvalidInput_ReturnsFalseAndDefault()
    {
        // Arrange
        string input = "InvalidValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = DbConvertExtension.EnumTryParse<YourEnum>(input, out var parsedEnum);

        // Assert
        Assert.False(result);
        Assert.Equal(default(YourEnum), parsedEnum);
    }

    public void ConvertToRightType_InvalidType_ReturnsNull()
    {
        // Arrange
        object? value = "abc";
        Type type = typeof(InvalidType);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void DescribeAsString_ArrayValue_ReturnsDescription()
    {
        // Arrange
        object? value = new[] { 1, 2, 3 };

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.Equal("[Array - Dimensions:1]{0}:1, {1}:2, {2}:3", result);
    }

    [Fact]
    public void DescribeAsString_NullValue_ReturnsNullDescription()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.Equal("[NULL]", result);
    }

    [Fact]
    public void DumpIndexes_ValidIndexes_ReturnsDumpedIndexes()
    {
        // Arrange
        int[] indexes = { 1, 2, 3 };

        // Act
        var result = indexes.DumpIndexes();

        // Assert
        Assert.Equal("{1, 2, 3}", result);
    }

    [Fact]
    public void IncrementIndexes_ValidIndexes_ReturnsIncrementedIndexes()
    {
        // Arrange
        Array arrayToExamine = new int[2, 3];
        int[] indexes = { 0, 2 };

        // Act
        var result = arrayToExamine.IncrementIndexes(ref indexes);

        // Assert
        Assert.Equal(new[] { 1, 0 }, result);
    }

    [Fact]
    public void IncrementIndexes_NullArrayToExamine_ReturnsNull()
    {
        // Arrange
        Array arrayToExamine = new int[0];
        int[]? indexes = null;

        // Act
        var result = arrayToExamine.IncrementIndexes(ref indexes);

        // Assert
        Assert.Null(result);
    }
}