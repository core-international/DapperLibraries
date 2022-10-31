using System.Globalization;
using SpreadsheetLibrary.Extensions.BaseTypes;
using static NUnit.Framework.Assert;

namespace SpreedsheetLibrary.Tests
{
    public class CleanTests
    {

        [Test]
        public void CleanEscapedCommaTests()
        {
            var values = new List<string>(new[] { "Value1", "\"Value2", " Value3", " Value4\"" });
            values.CleanEscapedComma(CultureInfo.InvariantCulture);
            That(values.Count, Is.EqualTo(2));
            That(values[1], Is.EqualTo("Value2, Value3, Value4"));
        }
    }
}