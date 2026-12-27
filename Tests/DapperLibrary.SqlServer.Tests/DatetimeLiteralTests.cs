using System;
using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class DatetimeLiteralTests
{
    // datetime stores 1/300 s: these milliseconds survive it, and differ from the minutes.
    private static readonly DateTime Value = new(2024, 2, 6, 23, 5, 9, 120);

    [Theory]
    [InlineData("it-IT")]
    [InlineData("en-US")]
    [InlineData("fi-FI")]
    public void SqlDatabaseModel_FormatsMillisecondsInEveryCulture(string culture)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture, false);

            Assert.Equal("CONVERT(datetime, '2024-02-06T23:05:09.120', 126)",
                new SqlDatabaseModel().FormatDatetimeAsString!(Value));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Theory]
    [InlineData("us_english")]
    [InlineData("Italian")]
    public void Server_ReadsBackTheSameValue(string language)
    {
        using var context = MockedSqlDapperContext.GetInstance();

        var read = context!.Operations.GetScalar<DateTime>(
            $"set language {language}; select {context.DatabaseModel.FormatDatetimeAsString!(Value)}");

        Assert.Equal(Value, read);
    }
}
