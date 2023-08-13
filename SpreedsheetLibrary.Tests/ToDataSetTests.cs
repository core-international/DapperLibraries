using System.Globalization;
using System.Text;
using ICSharpCode.SharpZipLib.Zip;
using SpreadsheetLibrary.BaseTypes;
using Assert = NUnit.Framework.Assert;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class ToDataSetTests
{
#if NET35 || NET40
    [Test]
    public void TestFileInfoExtensions()
    {
        foreach (var info in Directory.GetFiles("TestData", "*.*").Select(f => new FileInfo(f)))
        {
            ZipConstants.DefaultCodePage = Encoding.UTF8.CodePage;
            var dataSetAsync = info.ToDataSetAsync(CultureInfo.InvariantCulture).Result;
            var dataTableAsync = info.ToDataTableAsync(CultureInfo.InvariantCulture).Result;
            Assert.IsNotNull(dataSetAsync);
            Assert.IsNotNull(dataTableAsync);
        }
    }
#else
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
#endif
}