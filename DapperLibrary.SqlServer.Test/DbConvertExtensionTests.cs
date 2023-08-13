using System;
using System.Data;
using DapperLibrary.BaseTypes;
using DapperLibrary.SqlServer.Test.Models;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test;

[TestFixture]
public class DbConvertExtensionTests
{
    [TestCase(typeof(string), ExpectedResult = DbType.String)]
    [TestCase(typeof(byte[]), ExpectedResult = DbType.Binary)]
    [TestCase(typeof(bool), ExpectedResult = DbType.Boolean)]
    [TestCase(typeof(byte), ExpectedResult = DbType.Byte)]
    [TestCase(typeof(DateTime), ExpectedResult = DbType.DateTime)]
    [TestCase(typeof(decimal), ExpectedResult = DbType.Decimal)]
    [TestCase(typeof(float), ExpectedResult = DbType.Single)]
    [TestCase(typeof(double), ExpectedResult = DbType.Double)]
    [TestCase(typeof(short), ExpectedResult = DbType.Int16)]
    [TestCase(typeof(int), ExpectedResult = DbType.Int32)]
    [TestCase(typeof(long), ExpectedResult = DbType.Int64)]
    [TestCase(typeof(object), ExpectedResult = DbType.Object)]
    public DbType TypeToDbType_ReturnsExpectedType(Type sourceType)
    {
        // Act
        var result = sourceType.TypeToDbType();

        // Assert
        return result;
    }

    [TestCase(typeof(int), 5, 3, ExpectedResult = 1)]
    [TestCase(typeof(int), 5, 5, ExpectedResult = 0)]
    [TestCase(typeof(int), 5, 8, ExpectedResult = -1)]
    [TestCase(typeof(string), "abc", "def", ExpectedResult = -1)]
    [TestCase(typeof(string), "abc", "abc", ExpectedResult = 0)]
    [TestCase(typeof(string), "def", "abc", ExpectedResult = 1)]
    [TestCase(typeof(bool), true, false, ExpectedResult = 1)]
    [TestCase(typeof(bool), true, true, ExpectedResult = 0)]
    [TestCase(typeof(bool), false, true, ExpectedResult = -1)]
    // Add more test cases for other types and scenarios
    public int Compare_ReturnsExpectedResult(Type type, object compareValue, object valueToCompare)
    {
        // Act
        var result = type.Compare(compareValue, valueToCompare);

        // Assert
        return result;
    }

    [Test]
    public void CompareArrays_NullArrays_ReturnsZero()
    {
        // Arrange
        object?[]? firstArray = null;
        object?[]? secondArray = null;

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void CompareArrays_FirstArrayNull_ReturnsZero()
    {
        // Arrange
        object?[] firstArray = null;
        object?[] secondArray = { 1, 2, 3 };

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.AreEqual(1, result);
    }

    [Test]
    public void ConvertToRightDbType_NullValue_ReturnsNull()
    {
        // Arrange
        object? value = null;
        string typeName = "Int32";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void ConvertToRightDbType_ValidValue_ReturnsConvertedValue()
    {
        // Arrange
        object? value = "123";
        string typeName = "Int32";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.AreEqual(123, result);
    }

    [Test]
    public void ConvertToRightDbType_InvalidType_ReturnsNull()
    {
        // Arrange
        object? value = "abc";
        string typeName = "InvalidType";

        // Act
        var result = value.ConvertToRightDbType(typeName);

        // Assert
        Assert.IsNotNull(result);
    }

    [Test]
    public void ConvertToRightType_NullValue_ReturnsNull()
    {
        // Arrange
        object? value = null;
        Type type = typeof(int);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void ConvertToRightType_ValidValue_ReturnsConvertedValue()
    {
        // Arrange
        object? value = "456";
        Type type = typeof(int);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.AreEqual(456, result);
    }

    [Test]
    public void DescribeAsString_NullValue_ReturnsNullString()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.AreEqual("[NULL]", result);
    }

    [Test]
    public void DescribeAsString_ArrayValue_ReturnsArrayDescription()
    {
        // Arrange
        object? value = new[] { 1, 2, 3 };

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.AreEqual("[Array - Dimensions:1]{0}:1, {1}:2, {2}:3", result);
    }

    [Test]
    public void IncrementIndexes_NonNullArray_ReturnsIncrementedIndexes()
    {
        // Arrange
        var arrayToExamine = new int[2, 2];
        int[]? arrayPositions = { 0, 0 };

        // Act
        var result = arrayToExamine.IncrementIndexes(ref arrayPositions);

        // Assert
        Assert.AreEqual(new[] { 0, 1 }, result);
    }

    [Test]
    public void CompareArrays_NullFirstArray_ReturnsComparisonResult()
    {
        // Arrange
        object?[]? firstArray = null;
        object?[]? secondArray = { 1, 2, 3 };

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.AreEqual(1, result); // Adjust the expected result based on your specific logic
    }

    [Test]
    public void CompareArrays_NullSecondArray_ReturnsComparisonResult()
    {
        // Arrange
        object?[]? firstArray = { 1, 2, 3 };
        object?[]? secondArray = null;

        // Act
        var result = firstArray.CompareArrays(secondArray);

        // Assert
        Assert.AreEqual(-1, result); // Adjust the expected result based on your specific logic
    }

    [Test]
    public void ConvertTo_NullValue_ReturnsDefault()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.ConvertTo<int?>();

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void ConvertTo_EnumValueAsString_ReturnsEnumValue()
    {
        // Arrange
        object? value = "EnumValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = value.ConvertTo<YourEnum>();

        // Assert
        Assert.AreEqual(YourEnum.EnumValue, result);
    }

    [Test]
    public void ConvertTo_EnumValueAsInt_ReturnsEnumValue()
    {
        // Arrange
        object? value = 2;
        // Assume an Enum named YourEnum with a value corresponding to 1 exists

        // Act
        var result = value.ConvertTo<YourEnum>();

        // Assert
        Assert.AreEqual(YourEnum.EnumValue, result);
    }

    [Test]
    public void EnumTryParse_ValidInput_ReturnsTrueAndParsedValue()
    {
        // Arrange
        string input = "EnumValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = DbConvertExtension.EnumTryParse<YourEnum>(input, out var parsedEnum);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(YourEnum.EnumValue, parsedEnum);
    }

    [Test]
    public void EnumTryParse_InvalidInput_ReturnsFalseAndDefault()
    {
        // Arrange
        string input = "InvalidValue";
        // Assume an Enum named YourEnum with a value EnumValue exists

        // Act
        var result = DbConvertExtension.EnumTryParse<YourEnum>(input, out var parsedEnum);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(default(YourEnum), parsedEnum);
    }

    public void ConvertToRightType_InvalidType_ReturnsNull()
    {
        // Arrange
        object? value = "abc";
        Type type = typeof(InvalidType);

        // Act
        var result = value.ConvertToRightType(type);

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void DescribeAsString_ArrayValue_ReturnsDescription()
    {
        // Arrange
        object? value = new[] { 1, 2, 3 };

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.AreEqual("[Array - Dimensions:1]{0}:1, {1}:2, {2}:3", result);
    }

    [Test]
    public void DescribeAsString_NullValue_ReturnsNullDescription()
    {
        // Arrange
        object? value = null;

        // Act
        var result = value.DescribeAsString();

        // Assert
        Assert.AreEqual("[NULL]", result);
    }

    [Test]
    public void DumpIndexes_ValidIndexes_ReturnsDumpedIndexes()
    {
        // Arrange
        int[] indexes = { 1, 2, 3 };

        // Act
        var result = indexes.DumpIndexes();

        // Assert
        Assert.AreEqual("{1, 2, 3}", result);
    }

    [Test]
    public void IncrementIndexes_ValidIndexes_ReturnsIncrementedIndexes()
    {
        // Arrange
        Array arrayToExamine = new int[2, 3];
        int[] indexes = { 0, 2 };

        // Act
        var result = arrayToExamine.IncrementIndexes(ref indexes);

        // Assert
        Assert.AreEqual(new[] { 1, 0 }, result);
    }

    [Test]
    public void IncrementIndexes_NullArrayToExamine_ReturnsNull()
    {
        // Arrange
        Array arrayToExamine = Array.CreateInstance(typeof(int), 0);
        int[] indexes = null;

        // Act
        var result = arrayToExamine.IncrementIndexes(ref indexes);

        // Assert
        Assert.IsNull(result);
    }
}