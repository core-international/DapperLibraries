using System.Globalization;
using SpreadsheetLibrary.BaseTypes;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class ToDataSetTests
{
    [Fact]
    public async Task TestFileInfoExtensions()
    {
        foreach (var info in Directory.GetFiles("TestData", "*.*").Select(f => new FileInfo(f)))
        {
            var dataSetAsync = await info.ToDataSetAsync(CultureInfo.InvariantCulture);
            var dataTableAsync=await info.ToDataTableAsync(CultureInfo.InvariantCulture);
            Assert.NotNull(dataSetAsync);
            Assert.NotNull(dataTableAsync);
        }
    }
}