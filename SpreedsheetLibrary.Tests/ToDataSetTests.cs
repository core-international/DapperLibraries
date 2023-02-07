using System.Globalization;
using SpreadsheetLibrary.Extensions.BaseTypes;

namespace SpreedsheetLibrary.Tests
{
    public class ToDataSetTests
    {
        [Test]
        public async Task TestFileInfoExtensions()
        {
            foreach (var info in Directory.GetFiles("TestData", "*.*").Select(f => new FileInfo(f)))
            {
                var dataSetAsync = await info.ToDataSetAsync(CultureInfo.InvariantCulture);
                var dataTableAsync=await info.ToDataTableAsync(CultureInfo.InvariantCulture);
                Assert.IsNotNull(dataSetAsync);
                Assert.IsNotNull(dataTableAsync);
            }
        }
    }
}
