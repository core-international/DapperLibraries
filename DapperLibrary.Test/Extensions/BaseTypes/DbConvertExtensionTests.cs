using System.Data;
using DapperLibrary.BaseTypes;
using Xunit;

namespace DapperLibrary.Test.Extensions.BaseTypes;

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
    public void TypeToDbType_ReturnsCorrectDbType(Type sourceType, DbType expectedDbType)
    {
        // Act
        var result = sourceType.TypeToDbType();

        // Assert
        Assert.Equal(expectedDbType, result);
    }

    [Theory]
    [InlineData(typeof(int), 10, 5, -1)] // Less than
    [InlineData(typeof(int), 5, 10, 1)] // Greater than
    [InlineData(typeof(int), 5, 5, 0)]   // Equal
    [InlineData(typeof(string), "abc", "xyz", 1)] // String comparison
    public void Compare_ReturnsCorrectComparisonResult(Type type, object compareValue, object valueToCompare, int expectedResult)
    {
        // Act
        var result = type.Compare(valueToCompare, compareValue);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(new object[] { 1, "abc", true }, new object[] { 1, "abc", true }, 0)] // Equal arrays
    [InlineData(new object[] { 1, "abc", true }, new object[] { 1, "xyz", true }, -1)] // Different elements
    [InlineData(new object[] { 1, "abc", true }, new object[] { 1, "abc" }, -1)] // Different lengths
    public void CompareArrays_ReturnsCorrectComparisonResult(object[] firstArray, object[] secondArray, int expectedResult)
    {
        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void ConvertToRightDbType_ReturnsNullForNullValue()
    {
        // Arrange
        object? value = null;
        string typeName = "Int32";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData(null, "Int32", null)] // Null value
    [InlineData(123, "Int32", 123)]   // Valid conversion
    [InlineData("123", "Int32", 123)] // Valid conversion from string
    [InlineData("abc", "string", "abc")] // Invalid conversion from string
    public void ConvertToRightDbType_ReturnsCorrectResult(object? value, string typeName, object? expectedResult)
    {
        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(null, typeof(int?), null)]       // Null value
    [InlineData(123, typeof(int), 123)]          // Valid conversion
    [InlineData("123", typeof(int), 123)]        // Valid conversion from string
    [InlineData("abc", typeof(string), "abc")]       // Invalid conversion from string
    public void ConvertTo_ReturnsCorrectResult(object? value, Type targetType, object? expectedResult)
    {
        // Act
        var result = value.ConvertToRightType(targetType);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData("Int32", 123)] // Valid conversion
    [InlineData("String", "123")] // Valid conversion
    public void ConvertToRightType_ReturnsCorrectResult(string typeName, object? expectedResult)
    {
        // Arrange
        object? value = 123;

        // Act
        var result = value.ConvertToRightType(typeName);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(null, "[NULL]")]             // Null value
    [InlineData(123, "123")]                 // Integer
    [InlineData("abc", "\"abc\"")]           // String
    [InlineData('a', "'a'")]                 // Char
    [InlineData(new[] { 1, 2, 3 }, "[Array - Dimensions:1]{0}:1, {1}:2, {2}:3")] // Array
    public void DescribeAsString_ReturnsCorrectResult(object? value, string expectedResult)
    {
        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(new[] { 0, 1, 2 }, "{0, 1, 2}")] // Valid indexes
    [InlineData(new int[] { }, "{}")]                // Empty indexes
    [InlineData(null, "{}")]                         // Null indexes
    public void DumpIndexes_ReturnsCorrectResult(int[]? indexes, string expectedResult)
    {
        // Act
        var result = indexes.DumpIndexes();

        // Assert
        Assert.Equal(expectedResult, result);
    }

}
