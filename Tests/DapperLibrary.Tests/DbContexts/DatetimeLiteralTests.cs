using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.Generic.DbContexts;
using DapperLibrary.Model;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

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

            Assert.Equal("'2024-02-06 23:05:09.120'",
                new DefaultDatabaseModel().FormatDatetimeAsString!(value));
            Assert.Equal("'2024-02-06 23:05:09.120'",
                new GenericDatabaseModel().FormatDatetimeAsString!(value));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    private sealed class DefaultDatabaseModel : DatabaseModel
    {
        public override string BeginDelimiter { get; } = "[";

        public override string EndDelimiter { get; } = "]";

        public override string ParameterPrefix { get; } = "@";

        public override string Max { get; } = "MAX";

        public override IDatabaseModelTypes Types { get; } = null!;

        public override IDatabaseEnumTypes EnumTypes { get; } = null!;
    }
}
