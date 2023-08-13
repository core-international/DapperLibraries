using System.Reflection;
using SpreadsheetLibrary.BaseTypes;
using SpreadsheetLibrary.Excel;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class ContentHelperTests
{
#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void GetLength_Should_Return_File_Length()
    {
        // Arrange
        var fileInfoMock = new FileInfo(Assembly.GetExecutingAssembly().Location);
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        long length = contentHelper.GetLength();

        // Assert
        Assert.IsTrue(length>0);
    }

#if NET35 || NET40
    public void IsXlsm_Should_Return_Correct_Result()
    {
        var items = new (bool expectedResult, ExcelReaderFormat format)[]
        {
            new (true, ExcelReaderFormat.Xlsm),
            new (false, ExcelReaderFormat.Xlsx)
        };
        foreach (var valueTuple in items)
        {
            IsXlsm_Should_Return_Correct_Result(valueTuple.expectedResult, valueTuple.format);
        }
    }

    private void IsXlsm_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
#else
    [TestCase(true, ExcelReaderFormat.Xlsm)]
    [TestCase(false, ExcelReaderFormat.Xlsx)]
    public void IsXlsm_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
#endif
    {
        // Arrange
        var fileInfoMock = new FileInfo($"test.{format}");
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        bool result = contentHelper.IsXlsm();

        // Assert
        Assert.AreEqual(expectedResult, result);
    }

#if NET35 || NET40
    public void IsXlsx_Should_Return_Correct_Result()
    {
        var items = new (bool expectedResult, ExcelReaderFormat format)[]
        {
            new (false, ExcelReaderFormat.Xlsm),
            new (true, ExcelReaderFormat.Xlsx)
        };
        foreach (var valueTuple in items)
        {
            IsXlsx_Should_Return_Correct_Result(valueTuple.expectedResult, valueTuple.format);
        }
    }

    public void IsXlsx_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
#else
    [TestCase(true, ExcelReaderFormat.Xlsx)]
    [TestCase(false, ExcelReaderFormat.Xlsm)]
    public void IsXlsx_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
#endif
    {
        // Arrange
        var fileInfoMock = new FileInfo($"test.{format}");
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        bool result = contentHelper.IsXlsx();

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}