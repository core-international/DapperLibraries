using System.Globalization;
using DapperLibrary.Paradox.DbContexts;
using Xunit;

namespace DapperLibrary.Paradox.Tests;

public class DatetimeLiteralTests
{
    // A culture that separates hours and minutes with a dot, and one whose calendar counts other years.
    [Theory]
    [InlineData("en-US")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    public void FormatDatetimeAsString_IsTheSameInEveryCulture(string culture)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture, false);
            var value = new DateTime(2024, 2, 6, 23, 5, 9, 120);

            Assert.Equal("CAST('2024-02-06 23:05:09' AS TIMESTAMP)",
                new ParadoxDatabaseModel().FormatDatetimeAsString!(value));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
