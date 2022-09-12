using SpreadsheetLibrary.Extensions.BaseTypes;
using SpreadsheetLibrary.Extensions.Csv;

namespace SpreedsheetLibrary.Test
{
    public class CleanTests
    {

        [Test]
        public void CleanEscapedCommaTests()
        {
            var values = new List<string>(new[] { "Value1", "\"Value2", " Value3", " Value4\"" });
            values.CleanEscapedComma();

            Assert.AreEqual(2, values.Count);
            Assert.AreEqual("Value2, Value3, Value4", values[1]);
        }
    }
}
