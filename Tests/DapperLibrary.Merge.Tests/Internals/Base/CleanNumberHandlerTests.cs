using System.Globalization;
using DapperLibrary.Base;

namespace DapperLibrary.Merge.Tests.Base;

public class CleanNumberHandlerTests
{
    [Theory]
    [InlineData("12345", "12345")]
    [InlineData("12abc34", "1234")]
    [InlineData("!@#56$%^", "56")]
    [InlineData(" 98 76 ", "9876")]
    public void CleanNumber_String_RemovesNonDigits(string input, string expected)
    {
        var result = CleanNumberHandler.CleanNumber(input);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CleanNumber_RespectsCurrentCultureDecimalSeparator_Dot()
    {
        var originalCulture = Thread.CurrentThread.CurrentCulture;

        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US"); // decimal = '.'

            var result = CleanNumberHandler.CleanNumber("12.34.56");
            Assert.Equal("12.34.56", result);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void CleanNumber_RespectsCurrentCultureDecimalSeparator_Comma()
    {
        var originalCulture = Thread.CurrentThread.CurrentCulture;

        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE"); // decimal = ','

            var result = CleanNumberHandler.CleanNumber("12,34,56");
            Assert.Equal("12,34,56", result);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void CleanNumber_Object_StringInput_ReturnsCleanedString()
    {
        object input = "a1b2c3";
        var result = CleanNumberHandler.CleanNumber(input);
        Assert.Equal("123", result);
    }

    [Fact]
    public void CleanNumber_Object_NonString_ReturnsOriginalObject()
    {
        object input = 12345;
        var result = CleanNumberHandler.CleanNumber(input);
        Assert.Same(input, result);
    }
}