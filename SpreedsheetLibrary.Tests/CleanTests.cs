using System.Globalization;
using SpreadsheetLibrary.Csv;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class CleanTests
{

#if NET40 || NET35
    [Test]
#else
    [Test]
#endif
    public void CleanEscapedCommaTests()
    {
        var values = new List<string>(new[] { "Value1", "\"Value2", " Value3", " Value4\"" });
        values = CultureInfo.InvariantCulture.GetCommaHandler().CleanEscapedComma(values).ToList();
        Assert.IsTrue(values.Count == 2);
        Assert.IsTrue(values[1] == "Value2, Value3, Value4");
    }
}