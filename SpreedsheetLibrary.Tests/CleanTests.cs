using System.Globalization;
using SpreadsheetLibrary.Csv;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class CleanTests
{

    [Fact]
    public void CleanEscapedCommaTests()
    {
        var values = new List<string>(new[] { "Value1", "\"Value2", " Value3", " Value4\"" });
        values = CultureInfo.InvariantCulture.GetCommaHandler().CleanEscapedComma(values).ToList();
        Assert.True(values.Count == 2);
        Assert.True(values[1] == "Value2, Value3, Value4");
    }
}