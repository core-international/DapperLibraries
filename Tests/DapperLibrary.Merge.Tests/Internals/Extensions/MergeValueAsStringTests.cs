using System.Globalization;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Tests.TestModels;

namespace DapperLibrary.Merge.Tests.Extensions;

public class MergeValueAsStringTests
{
    [Theory]
    [InlineData("it-IT")]
    [InlineData("en-US")]
    [InlineData("fi-FI")]
    public void MergeValueAsString_DateTimeOffset_IsIso8601InEveryCulture(string culture)
    {
        var value = new DateTimeOffset(2024, 2, 6, 23, 5, 9, TimeSpan.FromHours(2));
        var previousCulture = CultureInfo.CurrentCulture;
        using var context = new TestDapperContext();
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture, false);

            Assert.Equal("'2024-02-06T23:05:09+02:00'", context.MergeValueAsString(value));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
