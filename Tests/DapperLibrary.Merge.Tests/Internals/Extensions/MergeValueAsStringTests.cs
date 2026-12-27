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

    [Fact]
    public void MergeValueAsString_DateTime_WritesTheValueWithTheProvidersFormatter()
    {
        using var context = new TestDapperContext();
        context.DatabaseModel.FormatDatetimeAsString = d => $"<{d:yyyyMMddHHmmssfff}>";

        Assert.Equal("<20240206230509123>",
            context.MergeValueAsString(new DateTime(2024, 2, 6, 23, 5, 9, 123)));
    }

    [Fact]
    public void MergeValueAsString_DateTimeBeforeTheMinimum_WritesTheMinimum()
    {
        using var context = new TestDapperContext();
        context.DatabaseModel.FormatDatetimeAsString = d => $"<{d:yyyyMMdd}>";

        Assert.Equal("<18000101>", context.MergeValueAsString(DateTime.MinValue));
        Assert.Equal("<19000101>", context.MergeValueAsString(new DateTime(1850, 1, 1), new DateTime(1900, 1, 1)));
    }

    [Fact]
    public void MergeValueAsString_DateTimeWithoutAFormatter_IsIso8601()
    {
        using var context = new TestDapperContext();
        context.DatabaseModel.FormatDatetimeAsString = null;

        Assert.Equal("'2024-02-06T23:05:09'", context.MergeValueAsString(new DateTime(2024, 2, 6, 23, 5, 9)));
    }
}
